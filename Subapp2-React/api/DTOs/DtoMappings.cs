using QuizCraft.Api.Models;

namespace QuizCraft.Api.DTOs;

// Converts between entities and DTOs. Entities never leave the API; controllers return these DTOs.
public static class DtoMappings
{
    // ----- Quiz -----
    public static QuizDto ToDto(this Quiz quiz) => new(
        quiz.Id, quiz.Module, quiz.Question, quiz.Answer,
        quiz.Alternative1, quiz.Alternative2, quiz.Alternative3,
        quiz.Tags.OrderBy(tag => tag.Name).Select(tag => new TagSummaryDto(tag.Id, tag.Name)).ToList());

    public static void ApplyTo(this QuizUpsertDto dto, Quiz quiz)
    {
        quiz.Module = dto.Module;
        quiz.Question = dto.Question.Trim();
        quiz.Answer = dto.Answer.Trim();
        quiz.Alternative1 = dto.Alternative1.Trim();
        quiz.Alternative2 = dto.Alternative2.Trim();
        quiz.Alternative3 = dto.Alternative3.Trim();
    }

    // ----- FlashCard -----
    public static FlashCardDto ToDto(this FlashCard card) => new(card.Id, card.Module, card.Question, card.Answer);

    public static FlashCard ToEntity(this FlashCardUpsertDto dto) => new()
    {
        Module = dto.Module,
        Question = dto.Question.Trim(),
        Answer = dto.Answer.Trim()
    };

    public static void ApplyTo(this FlashCardUpsertDto dto, FlashCard card)
    {
        card.Module = dto.Module;
        card.Question = dto.Question.Trim();
        card.Answer = dto.Answer.Trim();
    }

    // ----- FillInBlank -----
    public static FillInBlankDto ToDto(this FillInBlank item) => new(
        item.Id, item.Module, item.Question, item.Answer, item.Alternative1, item.Alternative2, item.Alternative3);

    public static FillInBlank ToEntity(this FillInBlankUpsertDto dto) => new()
    {
        Module = dto.Module,
        Question = dto.Question.Trim(),
        Answer = dto.Answer.Trim(),
        Alternative1 = dto.Alternative1.Trim(),
        Alternative2 = dto.Alternative2.Trim(),
        Alternative3 = dto.Alternative3.Trim()
    };

    public static void ApplyTo(this FillInBlankUpsertDto dto, FillInBlank item)
    {
        item.Module = dto.Module;
        item.Question = dto.Question.Trim();
        item.Answer = dto.Answer.Trim();
        item.Alternative1 = dto.Alternative1.Trim();
        item.Alternative2 = dto.Alternative2.Trim();
        item.Alternative3 = dto.Alternative3.Trim();
    }

    // ----- SortMatch -----
    public static SortMatchDto ToDto(this SortMatch pair) => new(pair.Id, pair.Module, pair.Term, pair.Definition);

    public static SortMatch ToEntity(this SortMatchUpsertDto dto) => new()
    {
        Module = dto.Module,
        Term = dto.Term.Trim(),
        Definition = dto.Definition.Trim()
    };

    public static void ApplyTo(this SortMatchUpsertDto dto, SortMatch pair)
    {
        pair.Module = dto.Module;
        pair.Term = dto.Term.Trim();
        pair.Definition = dto.Definition.Trim();
    }

    // ----- Material -----
    public static MaterialDto ToDto(this Material material) => new(
        material.Id, material.Module, material.Order, material.Title, material.Type, material.Url, material.Description);

    public static Material ToEntity(this MaterialUpsertDto dto) => new()
    {
        Module = dto.Module,
        Order = dto.Order,
        Title = dto.Title.Trim(),
        Type = dto.Type,
        Url = dto.Url.Trim(),
        Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim()
    };

    public static void ApplyTo(this MaterialUpsertDto dto, Material material)
    {
        material.Module = dto.Module;
        material.Order = dto.Order;
        material.Title = dto.Title.Trim();
        material.Type = dto.Type;
        material.Url = dto.Url.Trim();
        material.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
    }

    // ----- Tag -----
    public static TagDto ToDto(this Tag tag) => new(tag.Id, tag.Name, tag.Quizzes.Count);

    // ----- QuizAttempt -----
    public static QuizAttemptDto ToDto(this QuizAttempt attempt) => new(
        attempt.Id, attempt.Module, attempt.Score, attempt.Total, attempt.Percentage,
        attempt.Passed, attempt.PointsAwarded, attempt.CompletedAt);
}
