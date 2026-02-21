using DemoProject.Share;
using Microsoft.AspNetCore.Mvc;

namespace DemoProject.Controller;

[ApiController]
[Route("api/[controller]")]
public class UploadController : ControllerBase
{
    private readonly IWebHostEnvironment _env;

    public UploadController(IWebHostEnvironment env) => _env = env;

    [HttpPost("upload-file")]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0) return BadRequest("File trống");

        var extension = Path.GetExtension(file.FileName).ToLower();
        var validation = FileConfig.ValidateFile(file.FileName, file.Length);
    
        if (!validation.IsValid)
        {
            return BadRequest(validation.Message);
        }

        var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
        if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return Ok(new { url = $"/uploads/{Guid.NewGuid()}{Path.GetExtension(file.FileName)}" });
    }
}