using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace QuizCraft.Api.Infrastructure;

// Catches every exception that a controller or service does not handle itself, logs it,
// and returns a ProblemDetails JSON body instead of crashing or leaking a stack trace.
// Registered in Program.cs with AddExceptionHandler<GlobalExceptionHandler>() + app.UseExceptionHandler().
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<GlobalExceptionHandler> logger)
    {
        _problemDetailsService = problemDetailsService;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        int status;
        string title;
        string detail;

        switch (exception)
        {
            case DomainException domainException:
                // Expected rule violation: log as a warning, show the message to the user.
                _logger.LogWarning("Rule violation on {Method} {Path}: {Message}",
                    httpContext.Request.Method, httpContext.Request.Path, domainException.Message);
                status = domainException.StatusCode;
                title = status == StatusCodes.Status403Forbidden ? "Not allowed" : "The request could not be completed";
                detail = domainException.Message;
                break;

            case DbUpdateException:
                _logger.LogError(exception, "Database update failed on {Method} {Path}.",
                    httpContext.Request.Method, httpContext.Request.Path);
                status = StatusCodes.Status409Conflict;
                title = "Database conflict";
                detail = "The change could not be saved. The item may have been changed or deleted by someone else.";
                break;

            default:
                _logger.LogError(exception, "Unhandled exception on {Method} {Path}.",
                    httpContext.Request.Method, httpContext.Request.Path);
                status = StatusCodes.Status500InternalServerError;
                title = "Something went wrong";
                detail = "An unexpected error occurred. Please try again later.";
                break;
        }

        httpContext.Response.StatusCode = status;
        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path
            }
        });
    }
}
