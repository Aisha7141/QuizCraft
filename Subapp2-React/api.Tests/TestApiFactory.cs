using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace QuizCraft.Api.Tests;

public sealed class TestApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _spillConnection;
    private readonly SqliteConnection _identityConnection;
    private readonly Dictionary<string, string?> _previousEnvironment = new();

    public string AdminUserName { get; } = $"admin-{Guid.NewGuid().ToString("N")[..12]}";
    public string AdminEmail { get; } = $"{Guid.NewGuid():N}@example.test";
    public string AdminPassword { get; } = $"Admin{Guid.NewGuid():N}a1!";

    public TestApiFactory()
    {
        _spillConnection = OpenInMemoryDatabase("spill");
        _identityConnection = OpenInMemoryDatabase("identity");

        SetEnvironmentVariable("ConnectionStrings__SpillDbContextConnection", _spillConnection.ConnectionString);
        SetEnvironmentVariable("ConnectionStrings__DefaultConnection", _identityConnection.ConnectionString);
        SetEnvironmentVariable("SeedAdmin__UserName", AdminUserName);
        SetEnvironmentVariable("SeedAdmin__Email", AdminEmail);
        SetEnvironmentVariable("SeedAdmin__Password", AdminPassword);
        SetEnvironmentVariable(
            "Jwt__Key",
            Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(64)));
        SetEnvironmentVariable("Jwt__Issuer", "QuizCraft.Api.Tests");
        SetEnvironmentVariable("Jwt__Audience", "QuizCraft.Api.Tests");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder
            .UseEnvironment("Testing")
            .UseContentRoot(Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../api")));
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _spillConnection.Dispose();
            _identityConnection.Dispose();
            foreach (var (key, value) in _previousEnvironment)
            {
                Environment.SetEnvironmentVariable(key, value);
            }
        }
    }

    private void SetEnvironmentVariable(string name, string value)
    {
        _previousEnvironment[name] = Environment.GetEnvironmentVariable(name);
        Environment.SetEnvironmentVariable(name, value);
    }

    private static SqliteConnection OpenInMemoryDatabase(string name)
    {
        var connection = new SqliteConnection(
            $"Data Source=QuizCraft-{name}-{Guid.NewGuid():N};Mode=Memory;Cache=Shared");
        connection.Open();
        return connection;
    }
}
