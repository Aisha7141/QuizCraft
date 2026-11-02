using QuizCraft.Api.Models;

namespace QuizCraft.Api.Repositories;

public interface IQuizRepository : IRepository<Quiz>
{
    // All filters are optional; null means "don't filter on this".
    Task<List<Quiz>> SearchAsync(int? module, string? text, int? tagId);

    Task<List<Quiz>> GetByModuleAsync(int module);

    Task<List<Quiz>> GetByIdsAsync(IEnumerable<int> ids);

    // Number of quiz questions in each module, e.g. { 1: 5, 2: 5 }. Used by the progress rules.
    Task<Dictionary<int, int>> CountByModuleAsync();
}
