using QuizCraft.Api.Models;

namespace QuizCraft.Api.Repositories;

public interface IFlashCardRepository : IRepository<FlashCard>
{
    Task<List<FlashCard>> SearchAsync(int? module, string? text);
}
