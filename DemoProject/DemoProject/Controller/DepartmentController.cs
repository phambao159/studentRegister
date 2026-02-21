using DemoProject.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DemoProject.Controller;

[ApiController]
[Route("api/[controller]")]
public class DepartmentController : ControllerBase
{
    private readonly IUniversityDepartmentRepository _repo;
    public DepartmentController(IUniversityDepartmentRepository repo)
    {
        _repo = repo;
    }

    [HttpGet("{universityId}")]
    public async Task<IActionResult> GetDepartmentByUniversityId(string universityId)
    {
        var departs = await _repo.GetDepartmentByUniversityIdAsync(universityId);
        if (departs == null || !departs.Any())
        {
            return NotFound("Không tìm thấy danh sách khoa");
        }
        return Ok(departs);
    }
}