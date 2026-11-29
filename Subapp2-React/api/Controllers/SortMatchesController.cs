using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuizCraft.Api.DTOs;
using QuizCraft.Api.Infrastructure;
using QuizCraft.Api.Models;
using QuizCraft.Api.Repositories;
using QuizCraft.Api.Services;

namespace QuizCraft.Api.Controllers;

// /api/sortmatches - read for everyone, write for admins.
[ApiController]
[Route("api/[controller]")]
public class SortMatchesController : ControllerBase
{
    private readonly ISortMatchRepository _repository;
    private readonly IGameRoundService _gameRounds;
    private readonly IProgressService _progressService;
    private readonly ILogger<SortMatchesController> _logger;

    public SortMatchesController(
        ISortMatchRepository repository,
        IGameRoundService gameRounds,
        IProgressService progressService,
        ILogger<SortMatchesController> logger)
    {
        _repository = repository;
        _gameRounds = gameRounds;
        _progressService = progressService;
        _logger = logger;
    }

    // GET /api/sortmatches?module=1&search=css
    [HttpGet]
    public async Task<ActionResult<List<SortMatchDto>>> GetAll(
        [FromQuery, Range(GameRules.MinModule, GameRules.MaxModule)] int? module,
        [FromQuery, StringLength(100)] string? search)
    {
        var pairs = await _repository.SearchAsync(module, search);
        _logger.LogInformation("Returned {Count} sort & match pairs (module={Module}, search={Search}).", pairs.Count, module, search);
        return Ok(pairs.Select(pair => pair.ToDto()).ToList());
    }

    // GET /api/sortmatches/play?module=1
    [HttpGet("play")]
    public async Task<ActionResult<SortMatchPlayDto>> Play([FromQuery, Required, Range(GameRules.MinModule, GameRules.MaxModule)] int module)
    {
        var userId = User.GetUserId();
        if (userId != null)
        {
            await _progressService.EnsureModuleUnlockedAsync(userId, module);
        }

        return Ok(await _gameRounds.GetSortMatchRoundAsync(module));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SortMatchDto>> GetById(int id)
    {
        var pair = await _repository.GetByIdAsync(id);
        if (pair == null)
        {
            _logger.LogWarning("Sort & match pair {Id} not found.", id);
            return NotFound();
        }
        return Ok(pair.ToDto());
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<SortMatchDto>> Create(SortMatchUpsertDto dto)
    {
        var pair = await _repository.CreateAsync(dto.ToEntity());
        _logger.LogInformation("Sort & match pair {Id} created in module {Module}.", pair.Id, pair.Module);
        return CreatedAtAction(nameof(GetById), new { id = pair.Id }, pair.ToDto());
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Update(int id, SortMatchUpsertDto dto)
    {
        var pair = await _repository.GetByIdAsync(id);
        if (pair == null)
        {
            _logger.LogWarning("Sort & match pair {Id} not found for update.", id);
            return NotFound();
        }

        dto.ApplyTo(pair);
        await _repository.UpdateAsync(pair);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        return await _repository.DeleteAsync(id) ? NoContent() : NotFound();
    }
}
