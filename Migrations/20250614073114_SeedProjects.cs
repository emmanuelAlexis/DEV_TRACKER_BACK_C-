using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProjectTracker.Migrations
{
    /// <inheritdoc />
    public partial class SeedProjects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "Id", "CreatedAt", "Description", "ImagePath", "Link", "Status", "TechStack", "Title" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2025, 6, 14, 7, 31, 14, 74, DateTimeKind.Utc).AddTicks(4132), "Outil de suivi de projets CRUD avec Next.js et .NET", null, "http://localhost:3000/projects/1", "En cours", "Next.js, C#, PostgreSQL", "Dev Tracker" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2025, 6, 14, 7, 31, 14, 74, DateTimeKind.Utc).AddTicks(4486), "Gestion d'une bibliothèque avec Spring Boot", null, null, "Terminé", "Spring Boot;React;MySQL", "Library Manager" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(2025, 6, 14, 7, 31, 14, 74, DateTimeKind.Utc).AddTicks(4492), "Mini-banque avec Mobile Money pour DEVHUB 2025", null, "https://github.com/username/hackathon-bank", "En cours", "Laravel;Next.js;Flutter", "Hackathon Bank App" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"));

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"));
        }
    }
}
