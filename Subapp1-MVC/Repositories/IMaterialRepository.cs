using WebApp.Models;

namespace WebApp.Repositories
{
    // Contract for reading and saving learning materials.
    // The controller only knows this interface, not how the database works.
    public interface IMaterialRepository
    {
        // All materials for one module, same order as on Canvas
        Task<List<Material>> GetByModuleAsync(int module);
        
        // Materials for one module, filtered by type and search text (both optional)
        Task<List<Material>> SearchAsync(int module, MaterialType? type, string? search);

        // One material,null if it does not exist
        Task<Material?> GetByIdAsync(int id);

        // Write operations return false when persistence fails; delete also returns false when missing.
        Task<bool> CreateAsync(Material material);
        Task<bool> UpdateAsync(Material material);
        Task<bool> DeleteAsync(int id);

    }

}    