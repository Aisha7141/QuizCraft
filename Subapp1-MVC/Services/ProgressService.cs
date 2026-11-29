using WebApp.Models;
using WebApp.Repositories;
using WebApp.ViewModels.Spill;

namespace WebApp.Services;

public interface IProgressService
{
    Task<QuizResultViewModel> SubmitQuizAsync(
        string? userId,
        int module,
        IReadOnlyList<int> questionIds,
        IReadOnlyDictionary<int, string?> answers);

    Task<ProgressViewModel> GetProgressAsync(string userId);
    Task<bool> IsModuleUnlockedAsync(string userId, int module);
}

public sealed class QuizSubmissionException(string message) : Exception(message) { }

public class ProgressService : IProgressService
{
    private readonly IQuizRepository _quizzes;
    private readonly IQuizAttemptRepository _attempts;
    private readonly ILogger<ProgressService> _logger;

    public ProgressService(
        IQuizRepository quizzes,
        IQuizAttemptRepository attempts,
        ILogger<ProgressService> logger)
    {
        _quizzes = quizzes;
        _attempts = attempts;
        _logger = logger;
    }

    public async Task<QuizResultViewModel> SubmitQuizAsync(
        string? userId,
        int module,
        IReadOnlyList<int> questionIds,
        IReadOnlyDictionary<int, string?> answers)
    {
        if (module is < 1 or > 11)
        {
            throw new QuizSubmissionException("Choose a valid module.");
        }
        if (questionIds.Count is < 1 or > 20 || questionIds.Distinct().Count() != questionIds.Count)
        {
            throw new QuizSubmissionException("The quiz submission must contain between 1 and 20 unique questions.");
        }
        if (userId != null && !await IsModuleUnlockedAsync(userId, module))
        {
            throw new QuizSubmissionException("This module is locked. Pass the previous module quiz first.");
        }

        var quizzes = (await _quizzes.GetByIdsAsync(questionIds)).ToDictionary(quiz => quiz.Id);
        if (questionIds.Any(id => !quizzes.TryGetValue(id, out var quiz) || quiz.Module != module))
        {
            throw new QuizSubmissionException("One or more questions do not belong to this module. Start a new quiz round.");
        }

        var result = new QuizResultViewModel { Module = module };
        foreach (var id in questionIds)
        {
            var quiz = quizzes[id];
            answers.TryGetValue(id, out var submittedAnswer);
            var answer = string.IsNullOrWhiteSpace(submittedAnswer) ? null : submittedAnswer.Trim();
            result.Items.Add(new QuizResultItem
            {
                Question = quiz.Question,
                YourAnswer = answer,
                CorrectAnswer = quiz.Answer,
                IsCorrect = answer != null &&
                    string.Equals(answer, quiz.Answer.Trim(), StringComparison.OrdinalIgnoreCase),
            });
        }

        result.Percentage = result.Score * 100 / result.Total;
        result.Passed = result.Percentage >= PassPercentage;
        result.PassPercentage = PassPercentage;

        if (userId == null)
        {
            _logger.LogInformation(
                "Guest completed module {Module} quiz with {Score}/{Total} ({Percentage}%).",
                module, result.Score, result.Total, result.Percentage);
            return result;
        }

        var pointsForFirstPass = result.Passed ? CalculatePoints(result.Score, result.Total) : 0;
        var attempt = new QuizAttempt
        {
            UserId = userId,
            Module = module,
            Score = result.Score,
            Total = result.Total,
            Percentage = result.Percentage,
            Passed = result.Passed,
            PointsAwarded = pointsForFirstPass,
        };
        result.FirstPass = await _attempts.CreateWithFirstPassCheckAsync(attempt);
        result.PointsAwarded = result.FirstPass ? pointsForFirstPass : 0;
        result.IsSaved = true;
        result.NextModuleUnlocked = result.FirstPass && module < MaxModule;

        _logger.LogInformation(
            "User {UserId} completed module {Module} quiz: {Score}/{Total} ({Percentage}%), passed={Passed}, points={Points}.",
            userId, module, result.Score, result.Total, result.Percentage, result.Passed, result.PointsAwarded);
        return result;
    }

    public async Task<ProgressViewModel> GetProgressAsync(string userId)
    {
        var questionCounts = await _quizzes.CountByModuleAsync();
        var attempts = await _attempts.GetByUserAsync(userId);
        var unlocked = CalculateUnlockedModules(questionCounts, attempts);
        var modules = Enumerable.Range(MinModule, MaxModule).Select(module =>
        {
            var moduleAttempts = attempts.Where(attempt => attempt.Module == module).ToList();
            var bestPercentage = moduleAttempts.Count == 0 ? 0 : moduleAttempts.Max(attempt => attempt.Percentage);
            return new ModuleProgressItemViewModel
            {
                Module = module,
                QuizQuestionCount = questionCounts.GetValueOrDefault(module),
                Attempts = moduleAttempts.Count,
                BestPercentage = bestPercentage,
                Stars = CalculateStars(bestPercentage),
                Passed = moduleAttempts.Any(attempt => attempt.Passed),
                Unlocked = unlocked.Contains(module),
                PointsEarned = moduleAttempts.Sum(attempt => attempt.PointsAwarded),
            };
        }).ToList();

        return new ProgressViewModel
        {
            TotalPoints = modules.Sum(module => module.PointsEarned),
            ModulesPassed = modules.Count(module => module.Passed),
            PassPercentage = PassPercentage,
            ActivitiesCompleted = attempts.Count,
            CurrentModule = modules.FirstOrDefault(module => module.Unlocked && !module.Passed)?.Module
                ?? modules.LastOrDefault(module => module.Unlocked)?.Module
                ?? MinModule,
            Modules = modules,
            Attempts = attempts.Select(attempt => new QuizAttemptHistoryViewModel
            {
                Id = attempt.Id,
                Module = attempt.Module,
                Score = attempt.Score,
                Total = attempt.Total,
                Percentage = attempt.Percentage,
                Passed = attempt.Passed,
                PointsAwarded = attempt.PointsAwarded,
                CompletedAt = attempt.CompletedAt,
            }).ToList(),
        };
    }

    public async Task<bool> IsModuleUnlockedAsync(string userId, int module)
    {
        if (module is < MinModule or > MaxModule) return false;
        var questionCounts = await _quizzes.CountByModuleAsync();
        var attempts = await _attempts.GetByUserAsync(userId);
        return CalculateUnlockedModules(questionCounts, attempts).Contains(module);
    }

    public static HashSet<int> CalculateUnlockedModules(
        Dictionary<int, int> questionCounts,
        List<QuizAttempt> attempts)
    {
        var passedModules = attempts
            .Where(attempt => attempt.Passed)
            .Select(attempt => attempt.Module)
            .ToHashSet();
        var unlocked = new HashSet<int> { MinModule };

        for (var module = MinModule + 1; module <= MaxModule; module++)
        {
            var previous = module - 1;
            var previousCleared = passedModules.Contains(previous) ||
                                  questionCounts.GetValueOrDefault(previous) == 0;
            if (!unlocked.Contains(previous) || !previousCleared) break;
            unlocked.Add(module);
        }

        return unlocked;
    }

    public static int CalculatePoints(int score, int total)
    {
        var points = score * PointsPerCorrectAnswer;
        return total > 0 && score == total ? points + PerfectScoreBonus : points;
    }

    public static int CalculateStars(int percentage)
    {
        if (percentage >= 90) return 3;
        if (percentage >= 70) return 2;
        if (percentage >= 40) return 1;
        return 0;
    }

    private const int MinModule = 1;
    private const int MaxModule = 11;
    private const int PassPercentage = 70;
    private const int PointsPerCorrectAnswer = 10;
    private const int PerfectScoreBonus = 20;
}
