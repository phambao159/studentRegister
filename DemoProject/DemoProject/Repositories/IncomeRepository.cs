


namespace DemoProject.Repositories;

public class IncomeRepository : IIncomeRepository
{
    private readonly AppDbContext _context;
    public IncomeRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<List<Income>> GetIncomesAsync()
    {
        return await _context.Incomes
            .OrderBy(i => i.IncomeRange)
            .ToListAsync();
    }
}