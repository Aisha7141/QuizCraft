namespace QuizCraft.Api.DTOs;

// The kinds of content the search bar can look in.
public enum ContentType
{
    FlashCard,
    Quiz,
    FillInBlank,
    SortMatch,
    Material
}

// One hit in GET /api/search. Never contains quiz answers.
public record SearchResultDto(ContentType Type, int Id, int Module, string Title, string? Detail);
