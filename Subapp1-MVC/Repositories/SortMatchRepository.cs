using Microsoft.EntityFrameworkCore;
using WebApp.Models;

namespace WebApp.Repositories;

public class SortMatchRepository : ISortMatchRepository
{
    private readonly SpillDbContext _db;

    public SortMatchRepository(SpillDbContext db)
    {
        _db = db;
    }

    public Task<List<SortMatch>> GetByModuleAsync(int module) =>
        _db.SortMatches
            .Where(item => item.Module == module)
            .OrderBy(item => item.Id)
            .ToListAsync();
}
