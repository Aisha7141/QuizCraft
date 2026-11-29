using QuizCraft.Api.DTOs;
using QuizCraft.Api.Infrastructure;
using QuizCraft.Api.Models;
using QuizCraft.Api.Repositories;

namespace QuizCraft.Api.Services;

public interface IProgressService
{
    // Scores a quiz on the server. userId is null for guests (scored, but not saved).
    Task<QuizResultDto> SubmitQuizAsync(string? userId, QuizSubmitDto submission);

    Task<ProgressDto> GetProgressAsync(string userId);

    Task<List<QuizAttemptDto>> GetAttemptsAsync(string userId);

    // Throws a 403 DomainException when the user has not unlocked the module yet.
    Task EnsureModuleUnlockedAsync(string userId, int module);
}

// THE COMPLEX DOMAIN RULE
// -----------------------
// 1. Quizzes are scored on the server. The browser only sends question ids + chosen answers,
//    so the correct answers never have to be sent to the browser.
// 2. An attempt passes at 70 % or more (GameRules.PassPercentage).
// 3. Modules unlock in order: module 1 is always open, module N opens when module N-1 is passed.
//    A module without quiz questions cannot block the chain, so it is skipped over.
// 4. Points (10 per correct answer + 20 bonus for a perfect score) are awarded ONLY on the first
//    passing attempt of a module. Replaying a passed module gives 0 points, so points can't be farmed.
// 5. Logged-in users can't submit (or start) a quiz in a locked module. Guests can play everything,
//    but their results are not stored and they earn no points.
public class ProgressService : IProgressService
{
    private readonly IQuizRepository _quizzes;
    private readonly IQuizAttemptRepository _attempts;
    private readonly ILogger<ProgressService> _logger;

    public ProgressService(IQuizRepository quizzes, IQuizAttemptRepository attempts, ILogger<ProgressService> logger)
    {
        _quizzes = quizzes;
        _attempts = attempts;
        _logger = logger;
    }

    public async Task<QuizResultDto> SubmitQuizAsync(string? userId, QuizSubmitDto submission)
    {
        var module = submission.Module;
        var questionIds = submission.Answers.Select(answer => answer.QuestionId).ToList();

        if (questionIds.Distinct().Count() != questionIds.Count)
        {
            throw new DomainException("Each question can only be answered once per attempt.");
        }

        if (userId != null)
        {
            await EnsureModuleUnlockedAsync(userId, module);
        }

        // Load the real questions and check that they all belong to this module.
        var quizzes = (await _quizzes.GetByIdsAsync(questionIds)).ToDictionary(quiz => quiz.Id);
        var invalidIds = questionIds.Where(id => !quizzes.TryGetValue(id, out var quiz) || quiz.Module != module).ToList();
        if (invalidIds.Count > 0)
        {
            throw new DomainException(
                $"Question id(s) {string.Join(", ", invalidIds)} do not exist in module {module}. Start a new quiz round.");
        }

        // Score every answer, in the order the questions were shown.
        var items = submission.Answers.Select(answer =>
        {
            var quiz = quizzes[answer.QuestionId];
            var yourAnswer = string.IsNullOrWhiteSpace(answer.Answer) ? null : answer.Answer.Trim();
            var isCorrect = yourAnswer != null &&
                            string.Equals(yourAnswer, quiz.Answer.Trim(), StringComparison.OrdinalIgnoreCase);
            return new QuizResultItemDto(quiz.Id, quiz.Question, yourAnswer, quiz.Answer, isCorrect);
        }).ToList();

        var score = items.Count(item => item.IsCorrect);
        var total = items.Count;
        var percentage = score * 100 / total; // rounded down, so 69.9 % never counts as a pass
        var passed = percentage >= GameRules.PassPercentage;

        if (userId == null)
        {
            _logger.LogInformation("Guest finished module {Module} quiz with {Score}/{Total}.", module, score, total);
            return new QuizResultDto(module, score, total, percentage, passed,
                Saved: false, PointsAwarded: 0, FirstPass: false, NextModuleUnlocked: false, items);
        }

        // The repository checks and records the first pass in one transaction.
        var pointsForFirstPass = passed ? CalculatePoints(score, total) : 0;
        var attempt = new QuizAttempt
        {
            UserId = userId,
            Module = module,
            Score = score,
            Total = total,
            Percentage = percentage,
            Passed = passed,
            PointsAwarded = pointsForFirstPass,
            CompletedAt = DateTime.UtcNow
        };
        var firstPass = await _attempts.CreateWithFirstPassCheckAsync(attempt);
        var points = firstPass ? pointsForFirstPass : 0;

        var nextModuleUnlocked = firstPass && module < GameRules.MaxModule;

        _logger.LogInformation(
            "User {UserId} finished module {Module} quiz: {Score}/{Total} ({Percentage} %), passed={Passed}, points={Points}.",
            userId, module, score, total, percentage, passed, points);

        return new QuizResultDto(module, score, total, percentage, passed,
            Saved: true, points, firstPass, nextModuleUnlocked, items);
    }

    public async Task<ProgressDto> GetProgressAsync(string userId)
    {
        var questionCounts = await _quizzes.CountByModuleAsync();
        var attempts = await _attempts.GetByUserAsync(userId);
        var unlocked = CalculateUnlockedModules(questionCounts, attempts);

        var modules = Enumerable.Range(GameRules.MinModule, GameRules.MaxModule).Select(module =>
        {
            var moduleAttempts = attempts.Where(attempt => attempt.Module == module).ToList();
            return new ModuleProgressDto(
                module,
                questionCounts.GetValueOrDefault(module),
                moduleAttempts.Count,
                moduleAttempts.Count == 0 ? 0 : moduleAttempts.Max(attempt => attempt.Percentage),
                moduleAttempts.Any(attempt => attempt.Passed),
                unlocked.Contains(module),
                moduleAttempts.Sum(attempt => attempt.PointsAwarded));
        }).ToList();

        _logger.LogInformation("Progress loaded for user {UserId}: {Passed} modules passed.",
            userId, modules.Count(module => module.Passed));

        return new ProgressDto(
            modules.Sum(module => module.PointsEarned),
            modules.Count(module => module.Passed),
            GameRules.PassPercentage,
            modules);
    }

    public async Task<List<QuizAttemptDto>> GetAttemptsAsync(string userId)
    {
        var attempts = await _attempts.GetByUserAsync(userId);
        return attempts.Select(attempt => attempt.ToDto()).ToList();
    }

    public async Task EnsureModuleUnlockedAsync(string userId, int module)
    {
        var questionCounts = await _quizzes.CountByModuleAsync();
        var attempts = await _attempts.GetByUserAsync(userId);
        var unlocked = CalculateUnlockedModules(questionCounts, attempts);

        if (!unlocked.Contains(module))
        {
            _logger.LogWarning("User {UserId} tried to play locked module {Module}.", userId, module);
            throw new DomainException(
                $"Module {module} is locked. Score at least {GameRules.PassPercentage} % on an earlier module's quiz to unlock it.",
                StatusCodes.Status403Forbidden);
        }
    }

    // Rule 3: walk the modules in order. A module is unlocked when the previous one is unlocked
    // AND (passed OR has no quiz questions to pass).
    public static HashSet<int> CalculateUnlockedModules(Dictionary<int, int> questionCounts, List<QuizAttempt> attempts)
    {
        var passedModules = attempts.Where(attempt => attempt.Passed).Select(attempt => attempt.Module).ToHashSet();
        var unlocked = new HashSet<int> { GameRules.MinModule };

        for (var module = GameRules.MinModule + 1; module <= GameRules.MaxModule; module++)
        {
            var previous = module - 1;
            var previousCleared = passedModules.Contains(previous) || questionCounts.GetValueOrDefault(previous) == 0;
            if (unlocked.Contains(previous) && previousCleared)
            {
                unlocked.Add(module);
            }
            else
            {
                break; // everything after a locked module is locked too
            }
        }

        return unlocked;
    }

    // Rule 4
    public static int CalculatePoints(int score, int total)
    {
        var points = score * GameRules.PointsPerCorrectAnswer;
        if (total > 0 && score == total)
        {
            points += GameRules.PerfectScoreBonus;
        }
        return points;
    }
}
