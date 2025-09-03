namespace ProjectTracker.models;

public class Project
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }
    public string TechStack { get; set; }
    public string Status { get; set; }
    public string? Link { get; set; }
    public string? ImagePath { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}