using System.ComponentModel.DataAnnotations;
using QuizCraft.Api.Services;

namespace QuizCraft.Api.DTOs;

public record FillInBlankDto(
    int Id,
    int Module,
    string Question,
    string Answer,
    string Alternative1,
    string Alternative2,
    string Alternative3);

// Body for POST /api/fillinblanks and PUT /api/fillinblanks/{id}
public class FillInBlankUpsertDto : IValidatableObject
{
    public const string Blank = "____";

    [Range(GameRules.MinModule, GameRules.MaxModule, ErrorMessage = "Module must be between 1 and 11.")]
    public int Module { get; set; }

    [Required(ErrorMessage = "Sentence is required.")]
    [StringLength(300, MinimumLength = 5, ErrorMessage = "Sentence must be between 5 and 300 characters.")]
    public string Question { get; set; } = string.Empty;

    [Required(ErrorMessage = "The correct word is required.")]
    [StringLength(60, ErrorMessage = "The correct word can be at most 60 characters.")]
    public string Answer { get; set; } = string.Empty;

    [Required(ErrorMessage = "Alternative 1 is required.")]
    [StringLength(60)]
    public string Alternative1 { get; set; } = string.Empty;

    [Required(ErrorMessage = "Alternative 2 is required.")]
    [StringLength(60)]
    public string Alternative2 { get; set; } = string.Empty;

    [Required(ErrorMessage = "Alternative 3 is required.")]
    [StringLength(60)]
    public string Alternative3 { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // The sentence needs exactly one blank for the game to work.
        var blanks = CountBlanks(Question);
        if (blanks != 1)
        {
            yield return new ValidationResult(
                $"The sentence must contain exactly one blank written as {Blank}.",
                new[] { "question" });
        }

        var options = new[] { Answer, Alternative1, Alternative2, Alternative3 }
            .Where(option => !string.IsNullOrWhiteSpace(option))
            .Select(option => option.Trim().ToLowerInvariant())
            .ToList();

        if (options.Count == 4 && options.Distinct().Count() < 4)
        {
            yield return new ValidationResult(
                "The correct word and the three alternatives must all be different.",
                new[] { "answer" });
        }
    }

    private static int CountBlanks(string? text)
    {
        if (string.IsNullOrEmpty(text)) return 0;
        var count = 0;
        var index = text.IndexOf(Blank, StringComparison.Ordinal);
        while (index >= 0)
        {
            count++;
            index = text.IndexOf(Blank, index + Blank.Length, StringComparison.Ordinal);
        }
        return count;
    }
}

// One round of the game. The correct answer is included because the
// game checks the answer instantly in the browser (same as in Subapp 1).
public record FillInBlankPlayDto(int Id, string Question, string CorrectAnswer, List<string> Answers);
