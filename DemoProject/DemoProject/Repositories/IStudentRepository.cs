

namespace DemoProject.Repositories;

public interface IStudentRepository
{
    Task<List<Student>> GetStudentWithOptionsAsync(string? search, int page = 1, int pageSize = 10);
    Task <Student?> GetByIdAsync(string cccd);
    Task <Student> AddAsync(Student student);
    Task<int> CountAllAsync();
}