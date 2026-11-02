using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuizCraft.Api.DTOs;
using QuizCraft.Api.Infrastructure;
using QuizCraft.Api.Services;

namespace QuizCraft.Api.Controllers;

// /api/progress - the logged-in user's points, passed modules and unlocked modules.
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProgressController : ControllerBase
{
    private readonly IProgressService _progressService;
    private readonly ILogger<ProgressController> _logger;

    public ProgressController(IProgressService progressService, ILogger<ProgressController> logger)
    {
        _progressService = progressService;
        _logger = logger;
    }

    // GET /api/progress
    [HttpGet]
    public async Task<ActionResult<ProgressDto>> Get()
    {
        var userId = User.GetUserId();
        if (userId == null)
        {
            _logger.LogWarning("Progress requested with a token that has no user id.");
            return Unauthorized();
        }
        return Ok(await _progressService.GetProgressAsync(userId));
    }

    // GET /api/progress/attempts
    [HttpGet("attempts")]
    public async Task<ActionResult<List<QuizAttemptDto>>> GetAttempts()
    {
        var userId = User.GetUserId();
        if (userId == null)
        {
            return Unauthorized();
        }
        return Ok(await _progressService.GetAttemptsAsync(userId));
    }
}
