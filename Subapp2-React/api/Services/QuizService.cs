using QuizCraft.Api.DTOs;
using QuizCraft.Api.Infrastructure;
using QuizCraft.Api.Models;
using QuizCraft.Api.Repositories;

namespace QuizCraft.Api.Services;

public interface IQuizService
{
    Task<List<QuizDto>> SearchAsync(int? module, string? text, int? tagId);
    Task<QuizDto?> GetByIdAsync(int id);
    Task<QuizDto> CreateAsync(QuizUpsertDto dto);
    Task<bool> UpdateAsync(int id, QuizUpsertDto dto);
    Task<bool> DeleteAsync(int id);

    // One round of the quiz game: up to 5 random questions, answers shuffled, no correct answer.
    Task<QuizPlayDto> GetPlayRoundAsync(int module);
}

// Admin CRUD for quiz questions, including the tag links (many-to-many), and building game rounds.
public class QuizService : IQuizService
{
    private readonly IQuizRepository _quizzes;
    private readonly ITagRepository _tags;
    private readonly ILogger<QuizService> _logger;

    public QuizService(IQuizRepository quizzes, ITagRepository tags, ILogger<QuizService> logger)
    {
        _quizzes = quizzes;
        _tags = tags;
        _logger = logger;
    }

    public async Task<List<QuizDto>> SearchAsync(int? module, string? text, int? tagId)
    {
        var quizzes = await _quizzes.SearchAsync(module, text, tagId);
        _logger.LogInformation("Quiz search (module={Module}, text={Text}, tag={TagId}) returned {Count} questions.",
            module, text, tagId, quizzes.Count);
        return quizzes.Select(quiz => quiz.ToDto()).ToList();
    }

    public async Task<QuizDto?> GetByIdAsync(int id)
    {
        var quiz = await _quizzes.GetByIdAsync(id);
        return quiz?.ToDto();
    }

    public async Task<QuizDto> CreateAsync(QuizUpsertDto dto)
    {
        var tags = await LoadTagsAsync(dto.TagIds);

        var quiz = new Quiz
        {
            Module = dto.Module,
            Question = dto.Question.Trim(),
            Answer = dto.Answer.Trim(),
            Alternative1 = dto.Alternative1.Trim(),
            Alternative2 = dto.Alternative2.Trim(),
            Alternative3 = dto.Alternative3.Trim(),
            Tags = tags
        };

        await _quizzes.CreateAsync(quiz);
        _logger.LogInformation("Quiz question {Id} created in module {Module} with {TagCount} tags.",
            quiz.Id, quiz.Module, tags.Count);
        return quiz.ToDto();
    }

    public async Task<bool> UpdateAsync(int id, QuizUpsertDto dto)
    {
        var quiz = await _quizzes.GetByIdAsync(id); // loads the current tags too
        if (quiz == null)
        {
            _logger.LogWarning("Quiz question {Id} was not found for update.", id);
            return false;
        }

        var tags = await LoadTagsAsync(dto.TagIds);

        dto.ApplyTo(quiz);

        // Replace the links in the join table: EF removes the old QuizTag rows and adds the new ones.
        quiz.Tags.Clear();
        quiz.Tags.AddRange(tags);

        await _quizzes.UpdateAsync(quiz);
        _logger.LogInformation("Quiz question {Id} updated.", id);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _quizzes.DeleteAsync(id);
    }

    public async Task<QuizPlayDto> GetPlayRoundAsync(int module)
    {
        var quizzes = Shuffler.Shuffled(await _quizzes.GetByModuleAsync(module));

        var questions = quizzes
            .Take(GameRules.QuestionsPerRound)
            .Select(quiz => new QuizPlayQuestionDto(
                quiz.Id,
                quiz.Question,
                Shuffler.Shuffled(new[] { quiz.Answer, quiz.Alternative1, quiz.Alternative2, quiz.Alternative3 })))
            .ToList();

        _logger.LogInformation("Quiz round for module {Module} built with {Count} questions.", module, questions.Count);
        return new QuizPlayDto(module, questions);
    }

    // Every tag id must exist; otherwise the whole request is rejected with 400.
    private async Task<List<Tag>> LoadTagsAsync(List<int> tagIds)
    {
        var distinctIds = tagIds.Distinct().ToList();
        if (distinctIds.Count == 0)
        {
            return new List<Tag>();
        }

        var tags = await _tags.GetByIdsAsync(distinctIds);
        var missing = distinctIds.Except(tags.Select(tag => tag.Id)).ToList();
        if (missing.Count > 0)
        {
            throw new DomainException($"Unknown tag id(s): {string.Join(", ", missing)}.");
        }

        return tags;
    }
}
