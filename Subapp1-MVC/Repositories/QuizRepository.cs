using Microsoft.EntityFrameworkCore;
using WebApp.Models;

namespace WebApp.Repositories;

public class QuizRepository : IQuizRepository
{
    private readonly SpillDbContext _db;

    public QuizRepository(SpillDbContext db)
    {
        _db = db;
    }

    public Task<List<Quiz>> GetAllAsync() =>
        _db.Quiz.Include(quiz => quiz.Tags)
            .OrderBy(quiz => quiz.Module)
            .ThenBy(quiz => quiz.Id)
            .ToListAsync();

    public Task<List<Quiz>> GetByModuleAsync(int module) =>
        _db.Quiz.Where(quiz => quiz.Module == module)
            .OrderBy(quiz => quiz.Id)
            .ToListAsync();

    public Task<List<Quiz>> GetByIdsAsync(IEnumerable<int> ids)
    {
        var idList = ids.Distinct().ToList();
        return _db.Quiz.Where(quiz => idList.Contains(quiz.Id)).ToListAsync();
    }

    public Task<Quiz?> GetByIdAsync(int id) =>
        _db.Quiz.Include(quiz => quiz.Tags).FirstOrDefaultAsync(quiz => quiz.Id == id);

    public async Task<List<Tag>> GetOrCreateTagsAsync(IEnumerable<string> names)
    {
        var normalizedNames = names
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Select(name => name.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var tags = await _db.Tags.ToListAsync();
        var existingNames = tags.Select(tag => tag.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var newTags = normalizedNames
            .Where(name => existingNames.Add(name))
            .Select(name => new Tag { Name = name })
            .ToList();

        if (newTags.Count > 0)
        {
            _db.Tags.AddRange(newTags);
            await _db.SaveChangesAsync();
            tags.AddRange(newTags);
        }

        return tags
            .Where(tag => normalizedNames.Contains(tag.Name, StringComparer.OrdinalIgnoreCase))
            .ToList();
    }

    public Task<Dictionary<int, int>> CountByModuleAsync() =>
        _db.Quiz.GroupBy(quiz => quiz.Module)
            .Select(group => new { Module = group.Key, Count = group.Count() })
            .ToDictionaryAsync(group => group.Module, group => group.Count);

    public async Task CreateAsync(Quiz quiz)
    {
        _db.Quiz.Add(quiz);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Quiz quiz)
    {
        _db.Quiz.Update(quiz);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var quiz = await _db.Quiz.FindAsync(id);
        if (quiz == null) return false;

        _db.Quiz.Remove(quiz);
        await _db.SaveChangesAsync();
        return true;
    }
}
