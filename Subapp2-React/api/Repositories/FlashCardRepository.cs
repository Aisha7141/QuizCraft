using Microsoft.EntityFrameworkCore;
using QuizCraft.Api.Models;

namespace QuizCraft.Api.Repositories;

public class FlashCardRepository : Repository<FlashCard>, IFlashCardRepository
{
    public FlashCardRepository(SpillDbContext db, ILogger<FlashCardRepository> logger) : base(db, logger)
    {
    }

    protected override IQueryable<FlashCard> Query() =>
        Set.OrderBy(card => card.Module).ThenBy(card => card.Id);

    public async Task<List<FlashCard>> SearchAsync(int? module, string? text)
    {
        var query = Query();

        if (module.HasValue)
        {
            query = query.Where(card => card.Module == module.Value);
        }

        if (!string.IsNullOrWhiteSpace(text))
        {
            var pattern = LikePattern(text);
            query = query.Where(card =>
                EF.Functions.Like(card.Question, pattern) ||
                EF.Functions.Like(card.Answer, pattern));
        }

        return await query.ToListAsync();
    }
}
