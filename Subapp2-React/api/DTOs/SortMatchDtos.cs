using System.ComponentModel.DataAnnotations;
using QuizCraft.Api.Services;

namespace QuizCraft.Api.DTOs;

public record SortMatchDto(int Id, int Module, string Term, string Definition);

// Body for POST /api/sortmatches and PUT /api/sortmatches/{id}
public class SortMatchUpsertDto
{
    [Range(GameRules.MinModule, GameRules.MaxModule, ErrorMessage = "Module must be between 1 and 11.")]
    public int Module { get; set; }

    [Required(ErrorMessage = "Term is required.")]
    [StringLength(60, ErrorMessage = "Term can be at most 60 characters.")]
    public string Term { get; set; } = string.Empty;

    [Required(ErrorMessage = "Definition is required.")]
    [StringLength(300, MinimumLength = 3, ErrorMessage = "Definition must be between 3 and 300 characters.")]
    public string Definition { get; set; } = string.Empty;
}

// One round: terms in the original order, definitions shuffled.
// A term and a definition belong together when they have the same Id.
public record SortMatchItemDto(int Id, string Text);

public record SortMatchPlayDto(int Module, List<SortMatchItemDto> Terms, List<SortMatchItemDto> Definitions);
