

namespace DemoProject.Repositories;

public interface IUniversityDepartmentRepository
{
    Task<List<Department>> GetDepartmentByUniversityIdAsync(string universityId);
}