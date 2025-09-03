using Microsoft.EntityFrameworkCore;
using ProjectTracker.models;

namespace ProjectTracker.context
{
    public class ProjectDbContext:DbContext
    {
        public ProjectDbContext(DbContextOptions<ProjectDbContext> options) : base(options) { }

        public DbSet<Project> Projects { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Project>().HasData(
                new Project
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Title = "Dev Tracker",
                    Description = "Outil de suivi de projets CRUD avec Next.js et .NET",
                    TechStack = "Next.js, C#, PostgreSQL",
                    Status = "En cours",
                    Link = "http://localhost:3000/projects/1",
                    ImagePath = null,
                    CreatedAt = new DateTime(2024, 6, 1, 12, 0, 0, DateTimeKind.Utc)
                },
                new Project
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Title = "Library Manager",
                    Description = "Gestion d'une bibliothèque avec Spring Boot",
                    TechStack = "Spring Boot;React;MySQL",
                    Status = "Terminé",
                    Link = null,
                    ImagePath = null,
                    CreatedAt = new DateTime(2024, 6, 1, 12, 0, 0, DateTimeKind.Utc)
                },
                new Project
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    Title = "Hackathon Bank App",
                    Description = "Mini-banque avec Mobile Money pour DEVHUB 2025",
                    TechStack = "Laravel;Next.js;Flutter",
                    Status = "En cours",
                    Link = "https://github.com/username/hackathon-bank",
                    ImagePath = null,
                    CreatedAt = new DateTime(2024, 6, 1, 12, 0, 0, DateTimeKind.Utc)
                }
            );
        }

    }   
}