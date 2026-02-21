

namespace DemoProject.Repositories;

public class UniversityRepository : IUniversityRepository
{
    private readonly AppDbContext _context;
    public UniversityRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<University>> GetAllAsync()
    {
        return await _context.Universities
            .OrderBy(u => u.UniversityName)
            .ToListAsync();
    }
}