using Microsoft.EntityFrameworkCore;
using QuizCraft.Api.Models;

namespace QuizCraft.Api.Repositories;

public class SortMatchRepository : Repository<SortMatch>, ISortMatchRepository
{
    public SortMatchRepository(SpillDbContext db, ILogger<SortMatchRepository> logger) : base(db, logger)
    {
    }

    protected override IQueryable<SortMatch> Query() =>
        Set.OrderBy(pair => pair.Module).ThenBy(pair => pair.Id);

    public async Task<List<SortMatch>> SearchAsync(int? module, string? text)
    {
        var query = Query();

        if (module.HasValue)
        {
            query = query.Where(pair => pair.Module == module.Value);
        }

        if (!string.IsNullOrWhiteSpace(text))
        {
            var pattern = LikePattern(text);
            query = query.Where(pair =>
                EF.Functions.Like(pair.Term, pattern) ||
                EF.Functions.Like(pair.Definition, pattern));
        }

        return await query.ToListAsync();
    }
}
