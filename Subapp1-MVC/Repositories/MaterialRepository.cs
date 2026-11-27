using Microsoft.EntityFrameworkCore;
using WebApp.Models;

namespace WebApp.Repositories;

public class MaterialRepository : IMaterialRepository
{
    private readonly SpillDbContext _db;
    private readonly ILogger<MaterialRepository> _logger;

    public MaterialRepository(SpillDbContext db, ILogger<MaterialRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    public Task<List<Material>> GetByModuleAsync(int module)
    {
        return _db.Materials
            .Where(material => material.Module == module)
            .OrderBy(material => material.Order)
            .ToListAsync();
    }

    public Task<List<Material>> SearchAsync(int module, MaterialType? type, string? search)
    {
        var query = _db.Materials.Where(material => material.Module == module);

        if (type.HasValue)
        {
            query = query.Where(material => material.Type == type.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var text = search.Trim().ToLower();
            query = query.Where(material => material.Title.ToLower().Contains(text)
                || (material.Description != null && material.Description.ToLower().Contains(text)));
        }

        return query.OrderBy(material => material.Order).ToListAsync();
    }

    public async Task<Material?> GetByIdAsync(int id)
    {
        return await _db.Materials.FindAsync(id);
    }

    public async Task<bool> CreateAsync(Material material)
    {
        _db.Materials.Add(material);

        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Failed to create material {Title}.", material.Title);
            return false;
        }
    }

    public async Task<bool> UpdateAsync(Material material)
    {
        var existing = await _db.Materials.FindAsync(material.Id);
        if (existing == null)
        {
            _logger.LogWarning("Cannot update material {MaterialId}: it was not found.", material.Id);
            return false;
        }

        _db.Entry(existing).CurrentValues.SetValues(material);

        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Failed to update material {MaterialId}.", material.Id);
            return false;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var material = await _db.Materials.FindAsync(id);
        if (material == null)
        {
            _logger.LogWarning("Cannot delete material {MaterialId}: it was not found.", id);
            return false;
        }

        _db.Materials.Remove(material);

        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Failed to delete material {MaterialId}.", id);
            return false;
        }
    }
}
