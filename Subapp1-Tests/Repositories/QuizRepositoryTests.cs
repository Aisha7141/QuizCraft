using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using WebApp.Models;
using WebApp.Repositories;

namespace WebApp.Tests.Repositories;

public class QuizRepositoryTests
{
    [Fact]
    public async Task QuizRepository_CrudAndTags_WorkForExistingAndMissingRecords()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<SpillDbContext>()
            .UseSqlite(connection)
            .Options;
        await using var db = new SpillDbContext(options);
        await db.Database.EnsureCreatedAsync();
        var repository = new QuizRepository(db);

        var quiz = new Quiz
        {
            Module = 1,
            Question = "What is MVC?",
            Answer = "Model-View-Controller",
            Alternative1 = "Option 1",
            Alternative2 = "Option 2",
            Alternative3 = "Option 3",
            Tags = await repository.GetOrCreateTagsAsync(["mvc", "web"])
        };
        await repository.CreateAsync(quiz);

        var saved = await repository.GetByIdAsync(quiz.Id);
        Assert.NotNull(saved);
        Assert.Equal(2, saved.Tags.Count);
        Assert.Single(await repository.GetByModuleAsync(1));

        saved.Question = "Updated question";
        saved.Tags = await repository.GetOrCreateTagsAsync(["mvc"]);
        await repository.UpdateAsync(saved);

        var updated = await repository.GetByIdAsync(quiz.Id);
        Assert.Equal("Updated question", updated?.Question);
        Assert.Equal(new[] { "mvc" }, updated?.Tags.Select(tag => tag.Name));
        Assert.True(await repository.DeleteAsync(quiz.Id));
        Assert.False(await repository.DeleteAsync(quiz.Id));
    }
}
