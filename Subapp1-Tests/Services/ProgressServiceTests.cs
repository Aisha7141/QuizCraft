using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using WebApp.Models;
using WebApp.Repositories;
using WebApp.Services;

namespace WebApp.Tests.Services;

public class ProgressServiceTests
{
    private readonly Mock<IQuizRepository> _quizRepository = new();
    private readonly Mock<IQuizAttemptRepository> _attemptRepository = new();

    [Fact]
    public void CalculatePoints_AddsPerfectScoreBonusOnlyForPerfectAttempt()
    {
        Assert.Equal(70, ProgressService.CalculatePoints(7, 10));
        Assert.Equal(120, ProgressService.CalculatePoints(10, 10));
        Assert.Equal(0, ProgressService.CalculatePoints(0, 0));
    }

    [Theory]
    [InlineData(39, 0)]
    [InlineData(40, 1)]
    [InlineData(69, 1)]
    [InlineData(70, 2)]
    [InlineData(89, 2)]
    [InlineData(90, 3)]
    [InlineData(100, 3)]
    public void CalculateStars_UsesScoreThresholds(int percentage, int expectedStars)
    {
        Assert.Equal(expectedStars, ProgressService.CalculateStars(percentage));
    }

    [Fact]
    public async Task GetProgressAsync_OneStarAtFortyPercentDoesNotUnlockNextModule()
    {
        _quizRepository.Setup(repository => repository.CountByModuleAsync())
            .ReturnsAsync(new Dictionary<int, int> { [1] = 5, [2] = 5 });
        _attemptRepository.Setup(repository => repository.GetByUserAsync("user-1"))
            .ReturnsAsync([
                new QuizAttempt
                {
                    UserId = "user-1",
                    Module = 1,
                    Score = 2,
                    Total = 5,
                    Percentage = 40,
                    Passed = false,
                },
            ]);

        var progress = await CreateService().GetProgressAsync("user-1");

        Assert.Equal(1, progress.Modules[0].Stars);
        Assert.False(progress.Modules[0].Passed);
        Assert.False(progress.Modules[1].Unlocked);
    }

    [Fact]
    public void CalculateUnlockedModules_OpensFirstAndSkipsModulesWithoutQuestions()
    {
        var unlocked = ProgressService.CalculateUnlockedModules(
            new Dictionary<int, int> { [1] = 5, [2] = 0, [3] = 5 },
            [Attempt(module: 1, passed: true)]);

        Assert.Contains(1, unlocked);
        Assert.Contains(2, unlocked);
        Assert.Contains(3, unlocked);
    }

    [Fact]
    public void CalculateUnlockedModules_UnlocksNextOnlyAfterPassOrEmptyPreviousModule()
    {
        var unlocked = ProgressService.CalculateUnlockedModules(
            new Dictionary<int, int> { [1] = 5, [2] = 5, [3] = 5 },
            [Attempt(module: 1, passed: true)]);

        Assert.Contains(1, unlocked);
        Assert.Contains(2, unlocked);
        Assert.DoesNotContain(3, unlocked);
    }

    [Fact]
    public async Task SubmitQuizAsync_PassingFirstAttemptPersistsPointsAndUnlocksNextModule()
    {
        SetupQuestions(Question(1, "A"), Question(2, "B"), Question(3, "C"), Question(4, "D"), Question(5, "E"));
        _quizRepository.Setup(repository => repository.CountByModuleAsync())
            .ReturnsAsync(new Dictionary<int, int> { [1] = 5 });
        _attemptRepository.Setup(repository => repository.GetByUserAsync("user-1"))
            .ReturnsAsync([]);
        _attemptRepository.Setup(repository => repository.CreateWithFirstPassCheckAsync(It.IsAny<QuizAttempt>()))
            .ReturnsAsync(true);
        var service = CreateService();

        var result = await service.SubmitQuizAsync(
            "user-1",
            1,
            [1, 2, 3, 4, 5],
            new Dictionary<int, string?> { [1] = "A", [2] = "B", [3] = "C", [4] = "D" });

        Assert.Equal(80, result.Percentage);
        Assert.True(result.Passed);
        Assert.True(result.FirstPass);
        Assert.True(result.NextModuleUnlocked);
        Assert.Equal(40, result.PointsAwarded);
        _attemptRepository.Verify(repository => repository.CreateWithFirstPassCheckAsync(
            It.Is<QuizAttempt>(attempt =>
                attempt.UserId == "user-1" &&
                attempt.Score == 4 &&
                attempt.Passed &&
                attempt.PointsAwarded == 40)), Times.Once);
    }

    [Fact]
    public async Task SubmitQuizAsync_RepeatedPassingAttemptAwardsNoPoints()
    {
        SetupQuestions(Question(1, "A"));
        _quizRepository.Setup(repository => repository.CountByModuleAsync())
            .ReturnsAsync(new Dictionary<int, int>());
        _attemptRepository.Setup(repository => repository.GetByUserAsync("user-1"))
            .ReturnsAsync([]);
        _attemptRepository.Setup(repository => repository.CreateWithFirstPassCheckAsync(It.IsAny<QuizAttempt>()))
            .ReturnsAsync(false);

        var result = await CreateService().SubmitQuizAsync(
            "user-1", 1, [1], new Dictionary<int, string?> { [1] = "A" });

        Assert.True(result.Passed);
        Assert.False(result.FirstPass);
        Assert.Equal(0, result.PointsAwarded);
        Assert.False(result.NextModuleUnlocked);
    }

    [Fact]
    public async Task SubmitQuizAsync_GuestGetsResultWithoutSavingAttempt()
    {
        SetupQuestions(Question(1, "A"));

        var result = await CreateService().SubmitQuizAsync(
            null, 1, [1], new Dictionary<int, string?> { [1] = "A" });

        Assert.True(result.Passed);
        Assert.False(result.IsSaved);
        Assert.Equal(0, result.PointsAwarded);
        _attemptRepository.Verify(
            repository => repository.CreateWithFirstPassCheckAsync(It.IsAny<QuizAttempt>()),
            Times.Never);
    }

    [Theory]
    [InlineData(7, true)]
    [InlineData(6, false)]
    public async Task SubmitQuizAsync_UsesSeventyPercentPassThreshold(int correctCount, bool expectedPassed)
    {
        var questions = Enumerable.Range(1, 10)
            .Select(id => Question(id, $"Answer {id}"))
            .ToArray();
        SetupQuestions(questions);
        _quizRepository.Setup(repository => repository.CountByModuleAsync())
            .ReturnsAsync(new Dictionary<int, int>());
        _attemptRepository.Setup(repository => repository.GetByUserAsync("user-1"))
            .ReturnsAsync([]);
        _attemptRepository.Setup(repository => repository.CreateWithFirstPassCheckAsync(It.IsAny<QuizAttempt>()))
            .ReturnsAsync((QuizAttempt attempt) => attempt.Passed);
        var answers = Enumerable.Range(1, correctCount)
            .ToDictionary(id => id, id => (string?)$"Answer {id}");

        var result = await CreateService().SubmitQuizAsync("user-1", 1, questions.Select(question => question.Id).ToList(), answers);

        Assert.Equal(correctCount * 10, result.Percentage);
        Assert.Equal(expectedPassed, result.Passed);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(12)]
    public async Task SubmitQuizAsync_RejectsInvalidModule(int module)
    {
        var exception = await Assert.ThrowsAsync<QuizSubmissionException>(() =>
            CreateService().SubmitQuizAsync("user-1", module, [1], new Dictionary<int, string?>()));

        Assert.Contains("valid module", exception.Message);
    }

    [Fact]
    public async Task SubmitQuizAsync_RejectsDuplicateQuestionIds()
    {
        var exception = await Assert.ThrowsAsync<QuizSubmissionException>(() =>
            CreateService().SubmitQuizAsync("user-1", 1, [1, 1], new Dictionary<int, string?>()));

        Assert.Contains("unique questions", exception.Message);
    }

    [Fact]
    public async Task SubmitQuizAsync_RejectsQuestionsFromAnotherModule()
    {
        SetupQuestions(Question(1, "A", module: 2));
        _quizRepository.Setup(repository => repository.CountByModuleAsync())
            .ReturnsAsync(new Dictionary<int, int> { [1] = 5 });
        _attemptRepository.Setup(repository => repository.GetByUserAsync("user-1"))
            .ReturnsAsync([]);

        var exception = await Assert.ThrowsAsync<QuizSubmissionException>(() =>
            CreateService().SubmitQuizAsync("user-1", 1, [1], new Dictionary<int, string?>()));

        Assert.Contains("do not belong", exception.Message);
    }

    [Fact]
    public async Task SubmitQuizAsync_RejectsLockedModule()
    {
        SetupQuestions(Question(1, "A", module: 2));
        _quizRepository.Setup(repository => repository.CountByModuleAsync())
            .ReturnsAsync(new Dictionary<int, int> { [1] = 5, [2] = 1 });
        _attemptRepository.Setup(repository => repository.GetByUserAsync("user-1"))
            .ReturnsAsync([]);

        var exception = await Assert.ThrowsAsync<QuizSubmissionException>(() =>
            CreateService().SubmitQuizAsync("user-1", 2, [1], new Dictionary<int, string?>()));

        Assert.Contains("locked", exception.Message);
    }

    private ProgressService CreateService() =>
        new(_quizRepository.Object, _attemptRepository.Object, NullLogger<ProgressService>.Instance);

    private void SetupQuestions(params Quiz[] quizzes) =>
        _quizRepository.Setup(repository => repository.GetByIdsAsync(It.IsAny<IEnumerable<int>>()))
            .ReturnsAsync(quizzes.ToList());

    private static Quiz Question(int id, string answer, int module = 1) => new()
    {
        Id = id,
        Module = module,
        Question = $"Question {id}",
        Answer = answer,
        Alternative1 = "Alternative 1",
        Alternative2 = "Alternative 2",
        Alternative3 = "Alternative 3",
    };

    private static QuizAttempt Attempt(int module, bool passed) => new()
    {
        UserId = "user-1",
        Module = module,
        Score = passed ? 4 : 1,
        Total = 5,
        Percentage = passed ? 80 : 20,
        Passed = passed,
    };
}
