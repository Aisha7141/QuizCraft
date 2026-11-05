using Microsoft.EntityFrameworkCore;
using WebApp.Models;

namespace WebApp.Repositories
{
    // Reads learning materials from the database
    public class MaterialRepository : IMaterialRepository
    {
        private readonly SpillDbContext _db;
        private readonly ILogger<MaterialRepository> _logger;

        public MaterialRepository(SpillDbContext db, ILogger<MaterialRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        // All materials for one module, sorted like on Canvas
        public async Task<List<Material>> GetByModuleAsync(int module)
        {
            try
            {
                return await _db.Materials
                    .Where(m => m.Module == module)
                    .OrderBy(m => m.Order)
                    .ToListAsync();
            }
            catch (Exception e)
            {
                _logger.LogError(e, "[MaterialRepository] GetByModuleAsync failed for module {Module}", module);
                return new List<Material>();
            }
        }    

    }
} 
