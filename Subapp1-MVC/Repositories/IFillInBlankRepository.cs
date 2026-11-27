using WebApp.Models;

namespace WebApp.Repositories;

public interface IFillInBlankRepository
{
    Task<List<FillInBlank>> GetByModuleAsync(int module, int limit);
}
