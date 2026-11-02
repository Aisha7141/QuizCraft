using QuizCraft.Api.DTOs;
using QuizCraft.Api.Repositories;

namespace QuizCraft.Api.Services;

public interface IGameRoundService
{
    Task<List<FlashCardDto>> GetFlashCardRoundAsync(int module);
    Task<List<FillInBlankPlayDto>> GetFillInBlankRoundAsync(int module);
    Task<SortMatchPlayDto> GetSortMatchRoundAsync(int module);
}

// Builds one round of the practice games (the shuffling that HomeController did in Subapp 1).
// The quiz round is built by QuizService, because the quiz has scoring rules.
public class GameRoundService : IGameRoundService
{
    private readonly IFlashCardRepository _flashCards;
    private readonly IFillInBlankRepository _fillInBlanks;
    private readonly ISortMatchRepository _sortMatches;
    private readonly ILogger<GameRoundService> _logger;

    public GameRoundService(
        IFlashCardRepository flashCards,
        IFillInBlankRepository fillInBlanks,
        ISortMatchRepository sortMatches,
        ILogger<GameRoundService> logger)
    {
        _flashCards = flashCards;
        _fillInBlanks = fillInBlanks;
        _sortMatches = sortMatches;
        _logger = logger;
    }

    public async Task<List<FlashCardDto>> GetFlashCardRoundAsync(int module)
    {
        var cards = await _flashCards.SearchAsync(module, null);
        var round = Shuffler.Shuffled(cards).Take(GameRules.QuestionsPerRound).Select(card => card.ToDto()).ToList();
        _logger.LogInformation("Flashcard round for module {Module} built with {Count} cards.", module, round.Count);
        return round;
    }

    public async Task<List<FillInBlankPlayDto>> GetFillInBlankRoundAsync(int module)
    {
        var items = await _fillInBlanks.SearchAsync(module, null);
        var round = Shuffler.Shuffled(items)
            .Take(GameRules.QuestionsPerRound)
            .Select(item => new FillInBlankPlayDto(
                item.Id,
                item.Question,
                item.Answer,
                Shuffler.Shuffled(new[] { item.Answer, item.Alternative1, item.Alternative2, item.Alternative3 })))
            .ToList();
        _logger.LogInformation("Fill-in-the-blanks round for module {Module} built with {Count} sentences.", module, round.Count);
        return round;
    }

    public async Task<SortMatchPlayDto> GetSortMatchRoundAsync(int module)
    {
        var pairs = await _sortMatches.SearchAsync(module, null);
        var terms = pairs.Select(pair => new SortMatchItemDto(pair.Id, pair.Term)).ToList();
        var definitions = Shuffler.Shuffled(pairs.Select(pair => new SortMatchItemDto(pair.Id, pair.Definition)));
        _logger.LogInformation("Sort & match round for module {Module} built with {Count} pairs.", module, terms.Count);
        return new SortMatchPlayDto(module, terms, definitions);
    }
}
