using System.Data;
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

    public async Task<bool> CreateWithFirstPassCheckAsync(QuizAttempt attempt)
    {
        await using var transaction = await Db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var firstPass = attempt.Passed && !await Set.AnyAsync(existing =>
            existing.UserId == attempt.UserId && existing.Module == attempt.Module && existing.Passed);
        if (!firstPass)
        {
            attempt.PointsAwarded = 0;
        }

        await CreateAsync(attempt);
        await transaction.CommitAsync();
        return firstPass;
    }
}
