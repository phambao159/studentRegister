

namespace DemoProject.Repositories;

public interface IUniversityRepository
{
    Task<List<University>> GetAllAsync();
}