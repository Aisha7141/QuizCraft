using QuizCraft.Api.Models;

namespace QuizCraft.Api.Repositories;

public interface IMaterialRepository : IRepository<Material>
{
    Task<List<Material>> SearchAsync(int? module, string? text, MaterialType? type);
}
