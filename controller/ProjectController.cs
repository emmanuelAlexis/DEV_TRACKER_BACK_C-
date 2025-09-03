using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectTracker.context;
using ProjectTracker.dto;
using ProjectTracker.models;

namespace ProjectTracker.controller;

[ApiController]
[Route("api/projects")]
public class ProjectController : ControllerBase
{
    private readonly ProjectDbContext _context;
    private readonly IWebHostEnvironment _env;

    public ProjectController(ProjectDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _context.Projects.ToListAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project == null) return NotFound();
        return Ok(project);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] ProjectDto dto)
    {
        var imagePath = await SaveImage(dto.image);

        var project = new Project
        {
            Id = Guid.NewGuid(),
            Title = dto.title,
            Description = dto.description,
            TechStack = dto.techStack,
            Status = dto.status,
            Link = dto.link,
            ImagePath = imagePath
        };

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        return Ok(project);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromForm] ProjectDto dto)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project == null) return NotFound();

        project.Title = dto.title;
        project.Description = dto.description;
        project.TechStack = dto.techStack;
        project.Status = dto.status;
        project.Link = dto.link;

        if (dto.image != null)
        {
            var newImagePath = await SaveImage(dto.image);
            project.ImagePath = newImagePath;
        }

        await _context.SaveChangesAsync();
        return Ok(project);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project == null) return NotFound();

        if (!string.IsNullOrEmpty(project.ImagePath))
        {
            var fullPath = Path.Combine(_env.WebRootPath, project.ImagePath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));
            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }

        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private async Task<string?> SaveImage(IFormFile? image)
    {
        if (image == null) return null;

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
        var uploadPath = Path.Combine(_env.WebRootPath, "uploads");

        Directory.CreateDirectory(uploadPath);
        var filePath = Path.Combine(uploadPath, fileName);

        using var stream = new FileStream(filePath, FileMode.Create);
        await image.CopyToAsync(stream);

        return $"/uploads/{fileName}";
    }
}
