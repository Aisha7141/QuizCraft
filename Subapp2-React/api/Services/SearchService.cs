using QuizCraft.Api.DTOs;
using QuizCraft.Api.Repositories;

namespace QuizCraft.Api.Services;

public interface ISearchService
{
    Task<List<SearchResultDto>> SearchAsync(int? module, string? text, ContentType? type);
}

// Multi-parameter search across all content: module + free text + content type, all optional.
public class SearchService : ISearchService
{
    private const int MaxResults = 50;

    private readonly IFlashCardRepository _flashCards;
    private readonly IQuizRepository _quizzes;
    private readonly IFillInBlankRepository _fillInBlanks;
    private readonly ISortMatchRepository _sortMatches;
    private readonly IMaterialRepository _materials;
    private readonly ILogger<SearchService> _logger;

    public SearchService(
        IFlashCardRepository flashCards,
        IQuizRepository quizzes,
        IFillInBlankRepository fillInBlanks,
        ISortMatchRepository sortMatches,
        IMaterialRepository materials,
        ILogger<SearchService> logger)
    {
        _flashCards = flashCards;
        _quizzes = quizzes;
        _fillInBlanks = fillInBlanks;
        _sortMatches = sortMatches;
        _materials = materials;
        _logger = logger;
    }

    public async Task<List<SearchResultDto>> SearchAsync(int? module, string? text, ContentType? type)
    {
        var results = new List<SearchResultDto>();

        // The DbContext can only run one query at a time, so the searches run one after another.
        if (type is null or ContentType.FlashCard)
        {
            results.AddRange((await _flashCards.SearchAsync(module, text))
                .Select(card => new SearchResultDto(ContentType.FlashCard, card.Id, card.Module, card.Question, card.Answer)));
        }

        if (type is null or ContentType.Quiz)
        {
            // No answer in the result: quiz answers are only checked on the server.
            results.AddRange((await _quizzes.SearchAsync(module, text, null))
                .Select(quiz => new SearchResultDto(ContentType.Quiz, quiz.Id, quiz.Module, quiz.Question,
                    quiz.Tags.Count == 0 ? null : string.Join(", ", quiz.Tags.Select(tag => tag.Name)))));
        }

        if (type is null or ContentType.FillInBlank)
        {
            results.AddRange((await _fillInBlanks.SearchAsync(module, text))
                .Select(item => new SearchResultDto(ContentType.FillInBlank, item.Id, item.Module, item.Question, null)));
        }

        if (type is null or ContentType.SortMatch)
        {
            results.AddRange((await _sortMatches.SearchAsync(module, text))
                .Select(pair => new SearchResultDto(ContentType.SortMatch, pair.Id, pair.Module, pair.Term, pair.Definition)));
        }

        if (type is null or ContentType.Material)
        {
            results.AddRange((await _materials.SearchAsync(module, text, null))
                .Select(material => new SearchResultDto(ContentType.Material, material.Id, material.Module, material.Title, material.Url)));
        }

        _logger.LogInformation("Search (module={Module}, text={Text}, type={Type}) found {Count} results.",
            module, text, type, results.Count);

        return results.Take(MaxResults).ToList();
    }
}
