using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using WebApp.Models;
using WebApp.Repositories;

namespace WebApp.Tests.Repositories;

public class MaterialRepositoryTests
{
    [Fact]
    public async Task MaterialRepository_SearchAndCrud_WorkForExistingAndMissingRecords()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<SpillDbContext>()
            .UseSqlite(connection)
            .Options;
        await using var db = new SpillDbContext(options);
        await db.Database.EnsureCreatedAsync();
        var repository = new MaterialRepository(db, NullLogger<MaterialRepository>.Instance);
        var material = new Material
        {
            Module = 1,
            Order = 2,
            Type = MaterialType.Reading,
            Title = "MVC guide",
            Url = "https://example.com/mvc",
            Description = "Introduction to MVC"
        };
        await repository.CreateAsync(material);
        await repository.CreateAsync(new Material
        {
            Module = 2,
            Order = 1,
            Type = MaterialType.Reading,
            Title = "MVC in another module",
            Url = "https://example.com/other"
        });

        var searchResult = await repository.SearchAsync(1, MaterialType.Reading, "mvc");

        Assert.Equal(new[] { material.Id }, searchResult.Select(item => item.Id));
        Assert.True(await repository.UpdateAsync(new Material
        {
            Id = material.Id,
            Module = 1,
            Order = 3,
            Type = MaterialType.Demo,
            Title = "Updated MVC guide",
            Url = "https://example.com/updated"
        }));
        var updated = await repository.GetByIdAsync(material.Id);
        Assert.Equal("Updated MVC guide", updated?.Title);
        Assert.True(await repository.DeleteAsync(material.Id));
        Assert.Null(await repository.GetByIdAsync(material.Id));
        Assert.False(await repository.DeleteAsync(material.Id));
    }

    [Fact]
    public async Task SearchAsync_PropagatesDatabaseErrors()
    {
        var options = new DbContextOptionsBuilder<SpillDbContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;
        var db = new SpillDbContext(options);
        var repository = new MaterialRepository(db, NullLogger<MaterialRepository>.Instance);
        await db.DisposeAsync();

        await Assert.ThrowsAsync<ObjectDisposedException>(
            () => repository.SearchAsync(1, null, null));
    }
}
