namespace QuizCraft.Api.Infrastructure;

// Thrown by services when a request breaks a game rule (for example: the module is still locked,
// or a tag id does not exist). The global exception handler turns it into a ProblemDetails
// response with the given status code and the message as "detail", so the React app can show it.
public class DomainException : Exception
{
    public int StatusCode { get; }

    public DomainException(string message, int statusCode = StatusCodes.Status400BadRequest)
        : base(message)
    {
        StatusCode = statusCode;
    }
}
