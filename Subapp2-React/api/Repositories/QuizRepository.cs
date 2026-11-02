using Microsoft.EntityFrameworkCore;
using QuizCraft.Api.Models;

namespace QuizCraft.Api.Repositories;

public class QuizRepository : Repository<Quiz>, IQuizRepository
{
    public QuizRepository(SpillDbContext db, ILogger<QuizRepository> logger) : base(db, logger)
    {
    }

    // Always load the tags, and sort by module then id.
    protected override IQueryable<Quiz> Query() =>
        Set.Include(quiz => quiz.Tags)
           .OrderBy(quiz => quiz.Module)
           .ThenBy(quiz => quiz.Id);

    public override async Task<Quiz?> GetByIdAsync(int id)
    {
        return await Set.Include(quiz => quiz.Tags).FirstOrDefaultAsync(quiz => quiz.Id == id);
    }

    public async Task<List<Quiz>> SearchAsync(int? module, string? text, int? tagId)
    {
        var query = Query();

        if (module.HasValue)
        {
            query = query.Where(quiz => quiz.Module == module.Value);
        }

        if (!string.IsNullOrWhiteSpace(text))
        {
            var pattern = LikePattern(text);
            query = query.Where(quiz =>
                EF.Functions.Like(quiz.Question, pattern) ||
                EF.Functions.Like(quiz.Answer, pattern));
        }

        if (tagId.HasValue)
        {
            query = query.Where(quiz => quiz.Tags.Any(tag => tag.Id == tagId.Value));
        }

        return await query.ToListAsync();
    }

    public async Task<List<Quiz>> GetByModuleAsync(int module)
    {
        return await Query().Where(quiz => quiz.Module == module).ToListAsync();
    }

    public async Task<List<Quiz>> GetByIdsAsync(IEnumerable<int> ids)
    {
        var idList = ids.ToList();
        return await Set.Where(quiz => idList.Contains(quiz.Id)).ToListAsync();
    }

    public async Task<Dictionary<int, int>> CountByModuleAsync()
    {
        return await Set
            .GroupBy(quiz => quiz.Module)
            .Select(group => new { Module = group.Key, Count = group.Count() })
            .ToDictionaryAsync(row => row.Module, row => row.Count);
    }
}
