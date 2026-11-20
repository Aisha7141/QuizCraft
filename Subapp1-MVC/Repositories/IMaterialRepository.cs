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

    }

}    