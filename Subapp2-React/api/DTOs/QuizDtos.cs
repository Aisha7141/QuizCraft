using System.ComponentModel.DataAnnotations;
using QuizCraft.Api.Services;

namespace QuizCraft.Api.DTOs;

// ---------- Admin: full quiz question, including the correct answer ----------

public record QuizDto(
    int Id,
    int Module,
    string Question,
    string Answer,
    string Alternative1,
    string Alternative2,
    string Alternative3,
    List<TagSummaryDto> Tags);

// Body for POST /api/quizzes and PUT /api/quizzes/{id}
public class QuizUpsertDto : IValidatableObject
{
    [Range(GameRules.MinModule, GameRules.MaxModule, ErrorMessage = "Module must be between 1 and 11.")]
    public int Module { get; set; }

    [Required(ErrorMessage = "Question is required.")]
    [StringLength(300, MinimumLength = 5, ErrorMessage = "Question must be between 5 and 300 characters.")]
    public string Question { get; set; } = string.Empty;

    [Required(ErrorMessage = "The correct answer is required.")]
    [StringLength(200, ErrorMessage = "Answer can be at most 200 characters.")]
    public string Answer { get; set; } = string.Empty;

    [Required(ErrorMessage = "Alternative 1 is required.")]
    [StringLength(200, ErrorMessage = "Alternative 1 can be at most 200 characters.")]
    public string Alternative1 { get; set; } = string.Empty;

    [Required(ErrorMessage = "Alternative 2 is required.")]
    [StringLength(200, ErrorMessage = "Alternative 2 can be at most 200 characters.")]
    public string Alternative2 { get; set; } = string.Empty;

    [Required(ErrorMessage = "Alternative 3 is required.")]
    [StringLength(200, ErrorMessage = "Alternative 3 can be at most 200 characters.")]
    public string Alternative3 { get; set; } = string.Empty;

    [MaxLength(5, ErrorMessage = "A question can have at most 5 tags.")]
    public List<int> TagIds { get; set; } = new();

    // Rule across several fields: the four answer options must all be different,
    // otherwise the player could pick a "wrong" option that has the same text as the right one.
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var options = new[] { Answer, Alternative1, Alternative2, Alternative3 }
            .Where(option => !string.IsNullOrWhiteSpace(option))
            .Select(option => option.Trim().ToLowerInvariant())
            .ToList();

        if (options.Count == 4 && options.Distinct().Count() < 4)
        {
            yield return new ValidationResult(
                "The correct answer and the three alternatives must all be different.",
                new[] { "answer" });
        }
    }
}

// ---------- Player: one round of the quiz, without the correct answers ----------

public record QuizPlayQuestionDto(int Id, string Question, List<string> Answers);

public record QuizPlayDto(int Module, List<QuizPlayQuestionDto> Questions);

// Body for POST /api/quizzes/submit
public class QuizSubmitDto
{
    [Range(GameRules.MinModule, GameRules.MaxModule, ErrorMessage = "Module must be between 1 and 11.")]
    public int Module { get; set; }

    [Required]
    [MinLength(1, ErrorMessage = "Send at least one answer.")]
    [MaxLength(GameRules.MaxAnswersPerSubmission, ErrorMessage = "Too many answers in one submission.")]
    public List<QuizAnswerDto> Answers { get; set; } = new();
}

public class QuizAnswerDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Invalid question id.")]
    public int QuestionId { get; set; }

    // null or empty = the player skipped the question (counts as wrong).
    [StringLength(200)]
    public string? Answer { get; set; }
}

public record QuizResultItemDto(
    int QuestionId,
    string Question,
    string? YourAnswer,
    string CorrectAnswer,
    bool IsCorrect);

public record QuizResultDto(
    int Module,
    int Score,
    int Total,
    int Percentage,
    bool Passed,
    // false for guests: the result is scored but not stored
    bool Saved,
    int PointsAwarded,
    bool FirstPass,
    bool NextModuleUnlocked,
    List<QuizResultItemDto> Items);
