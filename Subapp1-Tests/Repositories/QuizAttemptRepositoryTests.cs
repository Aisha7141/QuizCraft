using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using WebApp.Models;
using WebApp.Repositories;

namespace WebApp.Tests.Repositories;

public class QuizAttemptRepositoryTests
{
    [Fact]
    public async Task Concurrent_first_passing_attempts_award_points_only_once()
    {
        var connectionString =
            $"Data Source=QuizAttemptTests-{Guid.NewGuid():N};Mode=Memory;Cache=Shared";
        await using var anchor = new SqliteConnection(connectionString);
        await anchor.OpenAsync();

        var options = new DbContextOptionsBuilder<SpillDbContext>()
            .UseSqlite(connectionString)
            .Options;
        await using (var setupContext = new SpillDbContext(options))
        {
            await setupContext.Database.EnsureCreatedAsync();
        }

        var submissions = Enumerable.Range(0, 8).Select(async _ =>
        {
            await using var context = new SpillDbContext(options);
            var attempt = new QuizAttempt
            {
                UserId = "user-1",
                Module = 1,
                Score = 1,
                Total = 1,
                Percentage = 100,
                Passed = true,
                PointsAwarded = 30,
            };
            var repository = new QuizAttemptRepository(context);
            var firstPass = await repository.CreateWithFirstPassCheckAsync(attempt);
            return (firstPass, attempt.PointsAwarded);
        });

        var results = await Task.WhenAll(submissions);

        Assert.Single(results, result => result.firstPass);
        Assert.Single(results, result => result.PointsAwarded > 0);
        await using var verifyContext = new SpillDbContext(options);
        Assert.Equal(8, await verifyContext.QuizAttempts.CountAsync());
        Assert.Equal(30, await verifyContext.QuizAttempts.SumAsync(attempt => attempt.PointsAwarded));
    }
}
