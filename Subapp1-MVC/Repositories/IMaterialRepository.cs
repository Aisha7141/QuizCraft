using WebApp.Models;

namespace WebApp.Repositories
{
    // Contract for reading and saving learning materials.
    // The controller only knows this interface, not how the database works.
    public interface IMaterialRepository
    {
        // All materials for one module, same order as on Canvas
        Task<List<Material>> GetByModuleAsync(int module);
    }
}    