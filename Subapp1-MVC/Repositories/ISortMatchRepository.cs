using WebApp.Models;

namespace WebApp.Repositories;

public interface ISortMatchRepository
{
    Task<List<SortMatch>> GetByModuleAsync(int module);
}
