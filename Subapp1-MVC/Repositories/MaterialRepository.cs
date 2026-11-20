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

                // Multi-parameter search: module + type + text
        public async Task<List<Material>> SearchAsync(int module, MaterialType? type, string? search)
        {
            try
            {
                var query = _db.Materials.Where(m => m.Module == module);

                if (type.HasValue)
                {
                    query = query.Where(m => m.Type == type.Value);
                }

                if (!string.IsNullOrWhiteSpace(search))
                {
                    var text = search.Trim().ToLower();
                    query = query.Where(m => m.Title.ToLower().Contains(text)
                        || (m.Description != null && m.Description.ToLower().Contains(text)));
                }

                return await query.OrderBy(m => m.Order).ToListAsync();
            }
            catch (Exception e)
            {
                _logger.LogError(e, "[MaterialRepository] SearchAsync failed for module {Module}", module);
                return new List<Material>();
            }
        }   

    }
} 
