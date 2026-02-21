using DemoProject.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DemoProject.Controller;

[ApiController]
[Route("api/[controller]")]
public class UniversityController : ControllerBase
{
    private readonly IUniversityRepository _repo;

    public UniversityController(IUniversityRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var universities = await _repo.GetAllAsync();
        
        if (universities == null || !universities.Any())
        {
            return NotFound("Không tìm thấy danh sách trường đại học.");
        }

        return Ok(universities);
    }
}