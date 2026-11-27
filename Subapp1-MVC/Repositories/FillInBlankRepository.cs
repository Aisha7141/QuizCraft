using Microsoft.EntityFrameworkCore;
using WebApp.Models;

namespace WebApp.Repositories;

public class FillInBlankRepository : IFillInBlankRepository
{
    private readonly SpillDbContext _db;

    public FillInBlankRepository(SpillDbContext db)
    {
        _db = db;
    }

    public Task<List<FillInBlank>> GetByModuleAsync(int module, int limit) =>
        _db.FillInBlanks
            .Where(item => item.Module == module)
            .OrderBy(item => item.Id)
            .Take(limit)
            .ToListAsync();
}
