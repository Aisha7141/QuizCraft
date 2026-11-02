using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuizCraft.Api.DTOs;
using QuizCraft.Api.Infrastructure;
using QuizCraft.Api.Models;
using QuizCraft.Api.Repositories;

namespace QuizCraft.Api.Controllers;

// /api/tags - topic tags for quiz questions (the many-to-many side). Read for everyone, write for admins.
[ApiController]
[Route("api/[controller]")]
public class TagsController : ControllerBase
{
    private readonly ITagRepository _repository;
    private readonly ILogger<TagsController> _logger;

    public TagsController(ITagRepository repository, ILogger<TagsController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<TagDto>>> GetAll()
    {
        var tags = await _repository.GetAllAsync();
        return Ok(tags.Select(tag => tag.ToDto()).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TagDto>> GetById(int id)
    {
        var tag = await _repository.GetByIdAsync(id);
        if (tag == null)
        {
            _logger.LogWarning("Tag {Id} not found.", id);
            return NotFound();
        }
        return Ok(tag.ToDto());
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<TagDto>> Create(TagUpsertDto dto)
    {
        await EnsureNameIsFreeAsync(dto.Name, null);

        var tag = await _repository.CreateAsync(new Tag { Name = dto.Name.Trim() });
        _logger.LogInformation("Tag {Id} '{Name}' created.", tag.Id, tag.Name);
        return CreatedAtAction(nameof(GetById), new { id = tag.Id }, tag.ToDto());
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Update(int id, TagUpsertDto dto)
    {
        var tag = await _repository.GetByIdAsync(id);
        if (tag == null)
        {
            _logger.LogWarning("Tag {Id} not found for update.", id);
            return NotFound();
        }

        await EnsureNameIsFreeAsync(dto.Name, id);

        tag.Name = dto.Name.Trim();
        await _repository.UpdateAsync(tag);
        return NoContent();
    }

    // Deleting a tag only removes its links to quiz questions; the questions stay.
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        return await _repository.DeleteAsync(id) ? NoContent() : NotFound();
    }

    private async Task EnsureNameIsFreeAsync(string name, int? currentId)
    {
        var existing = await _repository.GetByNameAsync(name);
        if (existing != null && existing.Id != currentId)
        {
            throw new DomainException($"A tag called '{existing.Name}' already exists.", StatusCodes.Status409Conflict);
        }
    }
}
