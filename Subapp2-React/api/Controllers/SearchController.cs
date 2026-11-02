using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using QuizCraft.Api.DTOs;
using QuizCraft.Api.Services;

namespace QuizCraft.Api.Controllers;

// /api/search?module=1&text=view&type=Quiz
// Searches all content at once. Every parameter is optional and they can be combined.
[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private readonly ISearchService _searchService;

    public SearchController(ISearchService searchService)
    {
        _searchService = searchService;
    }

    [HttpGet]
    public async Task<ActionResult<List<SearchResultDto>>> Search(
        [FromQuery, Range(GameRules.MinModule, GameRules.MaxMaterialModule)] int? module,
        [FromQuery, StringLength(100)] string? text,
        [FromQuery] ContentType? type)
    {
        return Ok(await _searchService.SearchAsync(module, text, type));
    }
}
