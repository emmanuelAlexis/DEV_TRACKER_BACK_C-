using System.ComponentModel.DataAnnotations;

namespace ProjectTracker.dto;

public class ProjectDto
{
    [Required]
    public string title { get; set; }

    public string? description { get; set; }
    public string techStack { get; set; }

    [Required]
    public string status { get; set; }

    public string? link { get; set; }

    public IFormFile? image { get; set; }
}