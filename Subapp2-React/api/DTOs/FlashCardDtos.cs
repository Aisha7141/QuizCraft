using System.ComponentModel.DataAnnotations;
using QuizCraft.Api.Services;

namespace QuizCraft.Api.DTOs;

public record FlashCardDto(int Id, int Module, string Question, string Answer);

// Body for POST /api/flashcards and PUT /api/flashcards/{id}
public class FlashCardUpsertDto
{
    [Range(GameRules.MinModule, GameRules.MaxModule, ErrorMessage = "Module must be between 1 and 11.")]
    public int Module { get; set; }

    [Required(ErrorMessage = "Question is required.")]
    [StringLength(300, MinimumLength = 5, ErrorMessage = "Question must be between 5 and 300 characters.")]
    public string Question { get; set; } = string.Empty;

    [Required(ErrorMessage = "Answer is required.")]
    [StringLength(500, ErrorMessage = "Answer can be at most 500 characters.")]
    public string Answer { get; set; } = string.Empty;
}
