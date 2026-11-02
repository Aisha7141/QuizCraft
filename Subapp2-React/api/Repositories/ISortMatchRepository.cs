using QuizCraft.Api.Models;

namespace QuizCraft.Api.Repositories;

public interface ISortMatchRepository : IRepository<SortMatch>
{
    Task<List<SortMatch>> SearchAsync(int? module, string? text);
}
