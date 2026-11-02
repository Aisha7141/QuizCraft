using QuizCraft.Api.Models;

namespace QuizCraft.Api.Repositories;

public interface ITagRepository : IRepository<Tag>
{
    Task<List<Tag>> GetByIdsAsync(IEnumerable<int> ids);

    // Case-insensitive, used to stop duplicate tag names.
    Task<Tag?> GetByNameAsync(string name);
}
