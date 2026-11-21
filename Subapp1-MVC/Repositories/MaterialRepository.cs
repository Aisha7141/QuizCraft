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

        public async Task<Material?> GetByIdAsync(int id)
        {
            try
            {
                return await _db.Materials.FindAsync(id);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "[MaterialRepository] GetByIdAsync failed for id {Id}", id);
                return null;
            }
        }
        
        //One material by id, null if it does not exist
        public async Task<bool> CreateAsync(Material material)
        {
            try
            {
                _db.Materials.Add(material);
                await _db.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "[MaterialRepository] CreateAsync failed for {Title}", material.Title);
                return false;
            }
        }
        
        // Admin: save changes to an existing material
        public async Task<bool> UpdateAsync(Material material)
        {
            try
            {
                _db.Materials.Update(material);
                await _db.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "[MaterialRepository] UpdateAsync failed for id {Id}", material.Id);
                return false;
            }
        }

        // Admin: delete a material, returns false if it does not exist.
        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var material = await _db.Materials.FindAsync(id);
                if (material == null)
                {
                    _logger.LogWarning("[MaterialRepository] DeleteAsync: material {Id} not found", id);
                    return false;
                }

                _db.Materials.Remove(material);
                await _db.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "[MaterialRepository] DeleteAsync failed for id {Id}", id);
                return false;
            }
        }
        


    }
} 
