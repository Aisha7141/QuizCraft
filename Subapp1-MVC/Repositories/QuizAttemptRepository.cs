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

    public Task<bool> HasPassedAsync(string userId, int module) =>
        _db.QuizAttempts.AnyAsync(attempt =>
            attempt.UserId == userId && attempt.Module == module && attempt.Passed);

    public async Task CreateAsync(QuizAttempt attempt)
    {
        _db.QuizAttempts.Add(attempt);
        await _db.SaveChangesAsync();
    }
}
