using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using WebApp.Models;
using WebApp.Repositories;

namespace WebApp.Tests.Repositories;

public class GameRepositoryTests
{
    [Fact]
    public async Task FlashCardRepository_GetByModule_FiltersOrdersAndLimits()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        using var db = await CreateDatabaseAsync(connection);
        db.Spill.AddRange(
            new FlashCard { Module = 2, Question = "Other module", Answer = "Answer" },
            new FlashCard { Module = 1, Question = "First", Answer = "Answer" },
            new FlashCard { Module = 1, Question = "Second", Answer = "Answer" });
        await db.SaveChangesAsync();

        var repository = new FlashCardRepository(db);

        var result = await repository.GetByModuleAsync(1, 1);

        var card = Assert.Single(result);
        Assert.Equal("First", card.Question);
    }

    [Fact]
    public async Task FlashCardRepository_CreatesUpdatesAndDeletes()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        using var db = await CreateDatabaseAsync(connection);
        var repository = new FlashCardRepository(db);
        var flashcard = new FlashCard { Module = 1, Question = "Question", Answer = "Answer" };

        await repository.CreateAsync(flashcard);
        Assert.True(await repository.UpdateAsync(new FlashCard
        {
            Id = flashcard.Id,
            Module = 2,
            Question = "Updated question",
            Answer = "Updated answer"
        }));

        var updated = await repository.GetByIdAsync(flashcard.Id);
        Assert.Equal("Updated question", updated?.Question);
        Assert.Equal(2, updated?.Module);
        Assert.True(await repository.DeleteAsync(flashcard.Id));
        Assert.False(await repository.DeleteAsync(flashcard.Id));
        Assert.False(await repository.UpdateAsync(new FlashCard
        {
            Id = int.MaxValue,
            Module = 1,
            Question = "Missing",
            Answer = "Missing"
        }));
    }

    [Fact]
    public async Task FillInBlankRepository_GetByModule_FiltersOrdersAndLimits()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        using var db = await CreateDatabaseAsync(connection);
        db.FillInBlanks.AddRange(
            TestFillInBlank(2, "Other module"),
            TestFillInBlank(1, "First"),
            TestFillInBlank(1, "Second"));
        await db.SaveChangesAsync();

        var repository = new FillInBlankRepository(db);

        var result = await repository.GetByModuleAsync(1, 1);

        var question = Assert.Single(result);
        Assert.Equal("First", question.Question);
    }

    [Fact]
    public async Task SortMatchRepository_GetByModule_FiltersAndOrders()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        using var db = await CreateDatabaseAsync(connection);
        db.SortMatches.AddRange(
            new SortMatch { Module = 2, Term = "Other module", Definition = "Definition" },
            new SortMatch { Module = 1, Term = "First", Definition = "Definition" },
            new SortMatch { Module = 1, Term = "Second", Definition = "Definition" });
        await db.SaveChangesAsync();

        var repository = new SortMatchRepository(db);

        var result = await repository.GetByModuleAsync(1);

        Assert.Equal(new[] { "First", "Second" }, result.Select(item => item.Term));
    }

    private static async Task<SpillDbContext> CreateDatabaseAsync(SqliteConnection connection)
    {
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<SpillDbContext>()
            .UseSqlite(connection)
            .Options;
        var db = new SpillDbContext(options);
        await db.Database.EnsureCreatedAsync();
        return db;
    }

    private static FillInBlank TestFillInBlank(int module, string question) => new()
    {
        Module = module,
        Question = question,
        Answer = "Answer",
        Alternative1 = "Alternative 1",
        Alternative2 = "Alternative 2",
        Alternative3 = "Alternative 3"
    };
}
