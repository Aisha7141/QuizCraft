using Microsoft.EntityFrameworkCore;
using QuizCraft.Api.Models;

namespace QuizCraft.Api.Repositories;

public class FillInBlankRepository : Repository<FillInBlank>, IFillInBlankRepository
{
    public FillInBlankRepository(SpillDbContext db, ILogger<FillInBlankRepository> logger) : base(db, logger)
    {
    }

    protected override IQueryable<FillInBlank> Query() =>
        Set.OrderBy(item => item.Module).ThenBy(item => item.Id);

    public async Task<List<FillInBlank>> SearchAsync(int? module, string? text)
    {
        var query = Query();

        if (module.HasValue)
        {
            query = query.Where(item => item.Module == module.Value);
        }

        if (!string.IsNullOrWhiteSpace(text))
        {
            var pattern = LikePattern(text);
            query = query.Where(item =>
                EF.Functions.Like(item.Question, pattern) ||
                EF.Functions.Like(item.Answer, pattern));
        }

        return await query.ToListAsync();
    }
}
