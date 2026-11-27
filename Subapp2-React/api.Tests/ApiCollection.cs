using Xunit;

namespace QuizCraft.Api.Tests;

[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class ApiCollection : ICollectionFixture<TestApiFactory>
{
    public const string Name = "API integration";
}
