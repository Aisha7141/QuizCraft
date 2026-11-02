using Microsoft.EntityFrameworkCore;
using QuizCraft.Api.Models;

namespace QuizCraft.Api.Repositories;

public class TagRepository : Repository<Tag>, ITagRepository
{
    public TagRepository(SpillDbContext db, ILogger<TagRepository> logger) : base(db, logger)
    {
    }

    // Include the quizzes so we can show how many questions use each tag.
    protected override IQueryable<Tag> Query() =>
        Set.Include(tag => tag.Quizzes).OrderBy(tag => tag.Name);

    public override async Task<Tag?> GetByIdAsync(int id)
    {
        return await Set.Include(tag => tag.Quizzes).FirstOrDefaultAsync(tag => tag.Id == id);
    }

    public async Task<List<Tag>> GetByIdsAsync(IEnumerable<int> ids)
    {
        var idList = ids.Distinct().ToList();
        return await Set.Where(tag => idList.Contains(tag.Id)).ToListAsync();
    }

    public async Task<Tag?> GetByNameAsync(string name)
    {
        var lowered = name.Trim().ToLower();
        return await Set.FirstOrDefaultAsync(tag => tag.Name.ToLower() == lowered);
    }
}
