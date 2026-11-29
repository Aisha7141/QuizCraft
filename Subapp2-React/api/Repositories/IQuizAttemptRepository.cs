using QuizCraft.Api.Models;

namespace QuizCraft.Api.Repositories;

public interface IQuizAttemptRepository : IRepository<QuizAttempt>
{
    // Newest first.
    Task<List<QuizAttempt>> GetByUserAsync(string userId);
    Task<bool> CreateWithFirstPassCheckAsync(QuizAttempt attempt);
}
