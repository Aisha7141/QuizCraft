using QuizCraft.Api.Models;

namespace QuizCraft.Api.Repositories;

public interface IFillInBlankRepository : IRepository<FillInBlank>
{
    Task<List<FillInBlank>> SearchAsync(int? module, string? text);
}
