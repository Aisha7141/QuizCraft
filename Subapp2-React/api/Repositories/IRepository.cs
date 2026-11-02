namespace QuizCraft.Api.Repositories;

// The CRUD operations every repository has. Each entity gets its own interface on top of this
// (IQuizRepository, IFlashCardRepository, ...) with the extra queries it needs, such as SearchAsync.
public interface IRepository<T> where T : class
{
    Task<List<T>> GetAllAsync();

    Task<T?> GetByIdAsync(int id);

    Task<T> CreateAsync(T entity);

    // The entity must be one that was loaded through this repository (it is tracked by EF Core).
    Task UpdateAsync(T entity);

    // Returns false when there was nothing to delete.
    Task<bool> DeleteAsync(int id);
}
