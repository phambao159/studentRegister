using DemoProject.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DemoProject.Controller;

[ApiController]
[Route("api/[controller]")]
public class IncomeController : ControllerBase
{
    private readonly IIncomeRepository _repo;
    public IncomeController(IIncomeRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllIcome()
    {
        var incomes = await _repo.GetIncomesAsync();
        if (incomes == null || !incomes.Any())
        {
            return NotFound("Không tìm thấy danh sách thu nhập.");
        }
        return Ok(incomes);
    }
}