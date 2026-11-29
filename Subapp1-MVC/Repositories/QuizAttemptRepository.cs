using System.Data;
using Microsoft.EntityFrameworkCore;
using WebApp.Models;

namespace WebApp.Repositories;

public class QuizAttemptRepository : IQuizAttemptRepository
{
    private readonly SpillDbContext _db;

    public QuizAttemptRepository(SpillDbContext db)
    {
        _db = db;
    }

    public Task<List<QuizAttempt>> GetByUserAsync(string userId) =>
        _db.QuizAttempts
            .Where(attempt => attempt.UserId == userId)
            .OrderByDescending(attempt => attempt.CompletedAt)
            .ToListAsync();

    public async Task<bool> CreateWithFirstPassCheckAsync(QuizAttempt attempt)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var firstPass = attempt.Passed && !await _db.QuizAttempts.AnyAsync(existing =>
            existing.UserId == attempt.UserId && existing.Module == attempt.Module && existing.Passed);
        if (!firstPass)
        {
            attempt.PointsAwarded = 0;
        }

        _db.QuizAttempts.Add(attempt);
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
        return firstPass;
    }
}
