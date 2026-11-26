using WebApp.Models;

namespace WebApp.Repositories;

public interface IQuizAttemptRepository
{
    Task<List<QuizAttempt>> GetByUserAsync(string userId);
    Task<bool> HasPassedAsync(string userId, int module);
    Task CreateAsync(QuizAttempt attempt);
}
