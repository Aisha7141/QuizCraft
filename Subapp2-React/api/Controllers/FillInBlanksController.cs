using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuizCraft.Api.DTOs;
using QuizCraft.Api.Infrastructure;
using QuizCraft.Api.Models;
using QuizCraft.Api.Repositories;
using QuizCraft.Api.Services;

namespace QuizCraft.Api.Controllers;

// /api/fillinblanks - read for everyone, write for admins.
[ApiController]
[Route("api/[controller]")]
public class FillInBlanksController : ControllerBase
{
    private readonly IFillInBlankRepository _repository;
    private readonly IGameRoundService _gameRounds;
    private readonly IProgressService _progressService;
    private readonly ILogger<FillInBlanksController> _logger;

    public FillInBlanksController(
        IFillInBlankRepository repository,
        IGameRoundService gameRounds,
        IProgressService progressService,
        ILogger<FillInBlanksController> logger)
    {
        _repository = repository;
        _gameRounds = gameRounds;
        _progressService = progressService;
        _logger = logger;
    }

    // GET /api/fillinblanks?module=1&search=view
    [HttpGet]
    public async Task<ActionResult<List<FillInBlankDto>>> GetAll(
        [FromQuery, Range(GameRules.MinModule, GameRules.MaxModule)] int? module,
        [FromQuery, StringLength(100)] string? search)
    {
        var items = await _repository.SearchAsync(module, search);
        _logger.LogInformation("Returned {Count} fill-in-the-blanks (module={Module}, search={Search}).", items.Count, module, search);
        return Ok(items.Select(item => item.ToDto()).ToList());
    }

    // GET /api/fillinblanks/play?module=1
    [HttpGet("play")]
    public async Task<ActionResult<List<FillInBlankPlayDto>>> Play([FromQuery, Required, Range(GameRules.MinModule, GameRules.MaxModule)] int module)
    {
        var userId = User.GetUserId();
        if (userId != null)
        {
            await _progressService.EnsureModuleUnlockedAsync(userId, module);
        }

        return Ok(await _gameRounds.GetFillInBlankRoundAsync(module));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<FillInBlankDto>> GetById(int id)
    {
        var item = await _repository.GetByIdAsync(id);
        if (item == null)
        {
            _logger.LogWarning("Fill-in-the-blank {Id} not found.", id);
            return NotFound();
        }
        return Ok(item.ToDto());
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<FillInBlankDto>> Create(FillInBlankUpsertDto dto)
    {
        var item = await _repository.CreateAsync(dto.ToEntity());
        _logger.LogInformation("Fill-in-the-blank {Id} created in module {Module}.", item.Id, item.Module);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item.ToDto());
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Update(int id, FillInBlankUpsertDto dto)
    {
        var item = await _repository.GetByIdAsync(id);
        if (item == null)
        {
            _logger.LogWarning("Fill-in-the-blank {Id} not found for update.", id);
            return NotFound();
        }

        dto.ApplyTo(item);
        await _repository.UpdateAsync(item);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        return await _repository.DeleteAsync(id) ? NoContent() : NotFound();
    }
}
