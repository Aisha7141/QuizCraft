using Microsoft.EntityFrameworkCore;
using QuizCraft.Api.Models;

namespace QuizCraft.Api.Repositories;

public class QuizAttemptRepository : Repository<QuizAttempt>, IQuizAttemptRepository
{
    public QuizAttemptRepository(SpillDbContext db, ILogger<QuizAttemptRepository> logger) : base(db, logger)
    {
    }

    protected override IQueryable<QuizAttempt> Query() =>
        Set.OrderByDescending(attempt => attempt.CompletedAt);

    public async Task<List<QuizAttempt>> GetByUserAsync(string userId)
    {
        return await Query().Where(attempt => attempt.UserId == userId).ToListAsync();
    }

    public async Task<bool> HasPassedAsync(string userId, int module)
    {
        return await Set.AnyAsync(attempt =>
            attempt.UserId == userId && attempt.Module == module && attempt.Passed);
    }
}
