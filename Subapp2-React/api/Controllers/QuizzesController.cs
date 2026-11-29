using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuizCraft.Api.DTOs;
using QuizCraft.Api.Infrastructure;
using QuizCraft.Api.Models;
using QuizCraft.Api.Services;
using System.ComponentModel.DataAnnotations;

namespace QuizCraft.Api.Controllers;

// /api/quizzes
// - Admin: full CRUD on quiz questions (these include the correct answer).
// - Players: GET play round (no answers) and POST submit (scored on the server).
[ApiController]
[Route("api/[controller]")]
public class QuizzesController : ControllerBase
{
    private readonly IQuizService _quizService;
    private readonly IProgressService _progressService;
    private readonly ILogger<QuizzesController> _logger;

    public QuizzesController(IQuizService quizService, IProgressService progressService, ILogger<QuizzesController> logger)
    {
        _quizService = quizService;
        _progressService = progressService;
        _logger = logger;
    }

    // GET /api/quizzes?module=1&search=route&tagId=2
    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<List<QuizDto>>> GetAll(
        [FromQuery, Range(GameRules.MinModule, GameRules.MaxModule)] int? module,
        [FromQuery, StringLength(100)] string? search,
        [FromQuery] int? tagId)
    {
        return Ok(await _quizService.SearchAsync(module, search, tagId));
    }

    // GET /api/quizzes/5
    [HttpGet("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<QuizDto>> GetById(int id)
    {
        var quiz = await _quizService.GetByIdAsync(id);
        if (quiz == null)
        {
            _logger.LogWarning("Quiz question {Id} not found.", id);
            return NotFound();
        }
        return Ok(quiz);
    }

    // POST /api/quizzes
    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<QuizDto>> Create(QuizUpsertDto dto)
    {
        var created = await _quizService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT /api/quizzes/5
    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Update(int id, QuizUpsertDto dto)
    {
        return await _quizService.UpdateAsync(id, dto) ? NoContent() : NotFound();
    }

    // DELETE /api/quizzes/5
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        return await _quizService.DeleteAsync(id) ? NoContent() : NotFound();
    }

    // GET /api/quizzes/play?module=1
    // Guests can play any module through the API. Authenticated users must have unlocked the requested module.
    [HttpGet("play")]
    [AllowAnonymous]
    public async Task<ActionResult<QuizPlayDto>> Play([FromQuery, Required, Range(GameRules.MinModule, GameRules.MaxModule)] int module)
    {
        var userId = User.GetUserId();
        if (userId != null)
        {
            await _progressService.EnsureModuleUnlockedAsync(userId, module);
        }
        return Ok(await _quizService.GetPlayRoundAsync(module));
    }

    // POST /api/quizzes/submit
    // Guests get their score back; logged-in users also get it saved, plus points on the first pass.
    [HttpPost("submit")]
    [AllowAnonymous]
    public async Task<ActionResult<QuizResultDto>> Submit(QuizSubmitDto submission)
    {
        var result = await _progressService.SubmitQuizAsync(User.GetUserId(), submission);
        return Ok(result);
    }
}
