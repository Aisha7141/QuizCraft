using WebApp.Models;

namespace WebApp.Repositories;

public interface IQuizRepository
{
    Task<List<Quiz>> GetAllAsync();
    Task<List<Quiz>> GetByModuleAsync(int module);
    Task<List<Quiz>> GetByIdsAsync(IEnumerable<int> ids);
    Task<Quiz?> GetByIdAsync(int id);
    Task<List<Tag>> GetOrCreateTagsAsync(IEnumerable<string> names);
    Task<Dictionary<int, int>> CountByModuleAsync();
    Task CreateAsync(Quiz quiz);
    Task UpdateAsync(Quiz quiz);
    Task<bool> DeleteAsync(int id);
}
