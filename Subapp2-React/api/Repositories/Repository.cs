using Microsoft.EntityFrameworkCore;
using QuizCraft.Api.Models;

namespace QuizCraft.Api.Repositories;

// Shared implementation of the CRUD methods. This is the only place (together with the
// subclasses) that talks to SpillDbContext, so controllers and services never touch EF Core directly.
public abstract class Repository<T> : IRepository<T> where T : class
{
    protected readonly SpillDbContext Db;
    protected readonly DbSet<T> Set;
    protected readonly ILogger Logger;

    protected Repository(SpillDbContext db, ILogger logger)
    {
        Db = db;
        Set = db.Set<T>();
        Logger = logger;
    }

    // Subclasses override this to add sorting or Include(...) for navigation properties.
    protected virtual IQueryable<T> Query() => Set;

    public virtual async Task<List<T>> GetAllAsync()
    {
        return await Query().ToListAsync();
    }

    public virtual async Task<T?> GetByIdAsync(int id)
    {
        return await Set.FindAsync(id);
    }

    public virtual async Task<T> CreateAsync(T entity)
    {
        Set.Add(entity);
        await Db.SaveChangesAsync();
        Logger.LogInformation("Created {Entity}.", typeof(T).Name);
        return entity;
    }

    public virtual async Task UpdateAsync(T entity)
    {
        Set.Update(entity);
        await Db.SaveChangesAsync();
        Logger.LogInformation("Updated {Entity}.", typeof(T).Name);
    }

    public virtual async Task<bool> DeleteAsync(int id)
    {
        var entity = await Set.FindAsync(id);
        if (entity == null)
        {
            Logger.LogWarning("Tried to delete {Entity} {Id}, but it does not exist.", typeof(T).Name, id);
            return false;
        }

        Set.Remove(entity);
        await Db.SaveChangesAsync();
        Logger.LogInformation("Deleted {Entity} {Id}.", typeof(T).Name, id);
        return true;
    }

    // Case-insensitive "contains" for SQLite (LIKE ignores case for ASCII letters).
    protected static string LikePattern(string text) => $"%{text.Trim()}%";
}
