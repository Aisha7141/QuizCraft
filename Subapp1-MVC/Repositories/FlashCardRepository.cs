using Microsoft.EntityFrameworkCore;
using WebApp.Models;

namespace WebApp.Repositories;

public class FlashCardRepository : IFlashCardRepository
{
    private readonly SpillDbContext _db;

    public FlashCardRepository(SpillDbContext db)
    {
        _db = db;
    }

    public Task<List<FlashCard>> GetAllAsync() =>
        _db.Spill
            .OrderBy(flashcard => flashcard.Module)
            .ThenBy(flashcard => flashcard.Id)
            .ToListAsync();

    public Task<List<FlashCard>> GetByModuleAsync(int module, int limit) =>
        _db.Spill
            .Where(flashcard => flashcard.Module == module)
            .OrderBy(flashcard => flashcard.Id)
            .Take(limit)
            .ToListAsync();

    public async Task<FlashCard?> GetByIdAsync(int id) =>
        await _db.Spill.FindAsync(id);

    public async Task CreateAsync(FlashCard flashcard)
    {
        _db.Spill.Add(flashcard);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(FlashCard flashcard)
    {
        var existing = await _db.Spill.FindAsync(flashcard.Id);
        if (existing == null) return false;

        existing.Module = flashcard.Module;
        existing.Question = flashcard.Question;
        existing.Answer = flashcard.Answer;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var flashcard = await _db.Spill.FindAsync(id);
        if (flashcard == null) return false;

        _db.Spill.Remove(flashcard);
        await _db.SaveChangesAsync();
        return true;
    }
}
