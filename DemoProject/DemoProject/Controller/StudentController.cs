using DemoProject.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DemoProject.Controller;

[ApiController]
[Route("api/[controller]")]
public class StudentController : ControllerBase
{
    private readonly IStudentRepository _repo;
    public StudentController(IStudentRepository repo) => _repo = repo;

    [HttpGet("search")]
    public async Task<IActionResult> GetStudents([FromQuery] string? search, [FromQuery] int page = 1) 
    {
        var students = await _repo.GetStudentWithOptionsAsync(search, page, 10);
        return Ok(students);
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateStudent([FromBody] Student? student)
    {
        if (student == null) return BadRequest("Dữ liệu không hợp lệ");
        
        await _repo.AddAsync(student);
        return Ok(student);
    }

    [HttpGet("/student/{cccd}")]
    public async Task<IActionResult> GetById(string cccd)
    {
        var student = await _repo.GetByIdAsync(cccd);
        if (student == null) return NotFound("Không tìm thấy sinh viên");
        return Ok(student);
    }

    [HttpGet("count")]
    public async Task<IActionResult> CountAll()
    {
        var count = await _repo.CountAllAsync();
        return Ok(count);
    }
}
