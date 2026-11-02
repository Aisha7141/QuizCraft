using Microsoft.EntityFrameworkCore;
using QuizCraft.Api.Models;

namespace QuizCraft.Api.Repositories;

public class MaterialRepository : Repository<Material>, IMaterialRepository
{
    public MaterialRepository(SpillDbContext db, ILogger<MaterialRepository> logger) : base(db, logger)
    {
    }

    // Same order as on Canvas.
    protected override IQueryable<Material> Query() =>
        Set.OrderBy(material => material.Module).ThenBy(material => material.Order);

    public async Task<List<Material>> SearchAsync(int? module, string? text, MaterialType? type)
    {
        var query = Query();

        if (module.HasValue)
        {
            query = query.Where(material => material.Module == module.Value);
        }

        if (type.HasValue)
        {
            query = query.Where(material => material.Type == type.Value);
        }

        if (!string.IsNullOrWhiteSpace(text))
        {
            var pattern = LikePattern(text);
            query = query.Where(material =>
                EF.Functions.Like(material.Title, pattern) ||
                (material.Description != null && EF.Functions.Like(material.Description, pattern)));
        }

        return await query.ToListAsync();
    }
}
