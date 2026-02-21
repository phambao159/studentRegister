

namespace DemoProject.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _dbContext;

    public StudentRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }


    public async Task<List<Student>> GetStudentWithOptionsAsync(string? search, int page = 1, int pageSize = 10)
    {
        int skip = (page - 1) * pageSize;

        var query = _dbContext.Students.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            string searchLower = search.ToLower();
            query = query.Where(s => s.Cccd.Contains(search) || s.FullName.ToLower().Contains(searchLower));
        }

        return await query
            .Include(s => s.University)
            .Include(s => s.Department)
            .Include(s => s.Income)
            .OrderBy(st => st.Cccd) 
            .Skip(skip)             
            .Take(pageSize)         
            .ToListAsync();
    }

    public async Task<Student?> GetByIdAsync(string cccd)
    {
        return await _dbContext.Students
            .Include(s => s.University)
            .Include(s => s.Department)
            .Include(s => s.Income)
            .FirstOrDefaultAsync(st => st.Cccd == cccd); 
    }

    public async Task<Student> AddAsync(Student student)
    {
        _dbContext.Students.Add(student);
        await _dbContext.SaveChangesAsync();
        return student;
    }

    public async Task<int> CountAllAsync()
    {
        return await _dbContext.Students.CountAsync();
    }
}
