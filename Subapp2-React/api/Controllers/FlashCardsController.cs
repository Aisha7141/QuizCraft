using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuizCraft.Api.DTOs;
using QuizCraft.Api.Infrastructure;
using QuizCraft.Api.Models;
using QuizCraft.Api.Repositories;
using QuizCraft.Api.Services;

namespace QuizCraft.Api.Controllers;

// /api/flashcards - read for everyone, write for admins.
[ApiController]
[Route("api/[controller]")]
public class FlashCardsController : ControllerBase
{
    private readonly IFlashCardRepository _repository;
    private readonly IGameRoundService _gameRounds;
    private readonly IProgressService _progressService;
    private readonly ILogger<FlashCardsController> _logger;

    public FlashCardsController(
        IFlashCardRepository repository,
        IGameRoundService gameRounds,
        IProgressService progressService,
        ILogger<FlashCardsController> logger)
    {
        _repository = repository;
        _gameRounds = gameRounds;
        _progressService = progressService;
        _logger = logger;
    }

    // GET /api/flashcards?module=1&search=layout
    [HttpGet]
    public async Task<ActionResult<List<FlashCardDto>>> GetAll(
        [FromQuery, Range(GameRules.MinModule, GameRules.MaxModule)] int? module,
        [FromQuery, StringLength(100)] string? search)
    {
        var cards = await _repository.SearchAsync(module, search);
        _logger.LogInformation("Returned {Count} flashcards (module={Module}, search={Search}).", cards.Count, module, search);
        return Ok(cards.Select(card => card.ToDto()).ToList());
    }

    // GET /api/flashcards/play?module=1
    [HttpGet("play")]
    public async Task<ActionResult<List<FlashCardDto>>> Play([FromQuery, Required, Range(GameRules.MinModule, GameRules.MaxModule)] int module)
    {
        var userId = User.GetUserId();
        if (userId != null)
        {
            await _progressService.EnsureModuleUnlockedAsync(userId, module);
        }

        return Ok(await _gameRounds.GetFlashCardRoundAsync(module));
    }

    // GET /api/flashcards/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<FlashCardDto>> GetById(int id)
    {
        var card = await _repository.GetByIdAsync(id);
        if (card == null)
        {
            _logger.LogWarning("Flashcard {Id} not found.", id);
            return NotFound();
        }
        return Ok(card.ToDto());
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<FlashCardDto>> Create(FlashCardUpsertDto dto)
    {
        var card = await _repository.CreateAsync(dto.ToEntity());
        _logger.LogInformation("Flashcard {Id} created in module {Module}.", card.Id, card.Module);
        return CreatedAtAction(nameof(GetById), new { id = card.Id }, card.ToDto());
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Update(int id, FlashCardUpsertDto dto)
    {
        var card = await _repository.GetByIdAsync(id);
        if (card == null)
        {
            _logger.LogWarning("Flashcard {Id} not found for update.", id);
            return NotFound();
        }

        dto.ApplyTo(card);
        await _repository.UpdateAsync(card);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        return await _repository.DeleteAsync(id) ? NoContent() : NotFound();
    }
}
