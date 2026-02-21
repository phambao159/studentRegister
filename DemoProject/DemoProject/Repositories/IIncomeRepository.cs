
namespace DemoProject.Repositories;

public interface IIncomeRepository
{
    Task<List<Income>> GetIncomesAsync();
}