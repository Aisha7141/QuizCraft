using WebApp.Models;

namespace WebApp.Repositories;

public interface IFlashCardRepository
{
    Task<List<FlashCard>> GetAllAsync();
    Task<List<FlashCard>> GetByModuleAsync(int module, int limit);
    Task<FlashCard?> GetByIdAsync(int id);
    Task CreateAsync(FlashCard flashcard);
    Task<bool> UpdateAsync(FlashCard flashcard);
    Task<bool> DeleteAsync(int id);
}
