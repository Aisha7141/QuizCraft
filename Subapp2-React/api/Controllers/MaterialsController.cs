using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuizCraft.Api.DTOs;
using QuizCraft.Api.Models;
using QuizCraft.Api.Repositories;
using QuizCraft.Api.Services;

namespace QuizCraft.Api.Controllers;

// /api/materials - learning resources per module. Read for everyone, write for admins.
[ApiController]
[Route("api/[controller]")]
public class MaterialsController : ControllerBase
{
    private readonly IMaterialRepository _repository;
    private readonly ILogger<MaterialsController> _logger;

    public MaterialsController(IMaterialRepository repository, ILogger<MaterialsController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    // GET /api/materials?module=1&search=mvc&type=Reading
    [HttpGet]
    public async Task<ActionResult<List<MaterialDto>>> GetAll(
        [FromQuery, Range(GameRules.MinModule, GameRules.MaxMaterialModule)] int? module,
        [FromQuery, StringLength(100)] string? search,
        [FromQuery] MaterialType? type)
    {
        var materials = await _repository.SearchAsync(module, search, type);
        _logger.LogInformation("Returned {Count} materials (module={Module}, search={Search}, type={Type}).",
            materials.Count, module, search, type);
        return Ok(materials.Select(material => material.ToDto()).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MaterialDto>> GetById(int id)
    {
        var material = await _repository.GetByIdAsync(id);
        if (material == null)
        {
            _logger.LogWarning("Material {Id} not found.", id);
            return NotFound();
        }
        return Ok(material.ToDto());
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<MaterialDto>> Create(MaterialUpsertDto dto)
    {
        var material = await _repository.CreateAsync(dto.ToEntity());
        _logger.LogInformation("Material {Id} created in module {Module}.", material.Id, material.Module);
        return CreatedAtAction(nameof(GetById), new { id = material.Id }, material.ToDto());
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Update(int id, MaterialUpsertDto dto)
    {
        var material = await _repository.GetByIdAsync(id);
        if (material == null)
        {
            _logger.LogWarning("Material {Id} not found for update.", id);
            return NotFound();
        }

        dto.ApplyTo(material);
        await _repository.UpdateAsync(material);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        return await _repository.DeleteAsync(id) ? NoContent() : NotFound();
    }
}
