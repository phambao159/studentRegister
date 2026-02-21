

namespace DemoProject.Repositories;

public class UniversityDepartmentRepository : IUniversityDepartmentRepository
{
    private readonly AppDbContext _dbContext;

    public UniversityDepartmentRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<List<Department>> GetDepartmentByUniversityIdAsync(string universityId)
    {
        return await _dbContext.UniversityDepartments
            .Where(u => u.UniversityId == universityId)
            .Select(ud => ud.Department!) 
            .ToListAsync();
    }
}