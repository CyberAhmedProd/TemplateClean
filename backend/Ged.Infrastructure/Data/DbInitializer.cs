using Ged.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ged.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(GedDbContext context)
    {
        await context.Database.MigrateAsync();

        if (await context.Roles.AnyAsync())
            return;

        // Seed Roles
        var adminRole = new Role("Admin", "Administrator role");
        var userRole = new Role("User", "Standard user role");
        
        await context.Roles.AddRangeAsync(adminRole, userRole);
        await context.SaveChangesAsync();

        // Seed Admin User
        var adminUser = new User(
            "admin",
            "admin@ged.com",
            BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            adminRole.Id
        );

        await context.Users.AddAsync(adminUser);
        await context.SaveChangesAsync();

        // Seed Document Types
        var documentTypes = new[]
        {
            new DocumentType("PDF", "PDF Documents", ".pdf"),
            new DocumentType("Word", "Word Documents", ".doc,.docx"),
            new DocumentType("Excel", "Excel Spreadsheets", ".xls,.xlsx"),
            new DocumentType("Image", "Image Files", ".jpg,.jpeg,.png,.gif")
        };

        await context.DocumentTypes.AddRangeAsync(documentTypes);
        await context.SaveChangesAsync();

        // Seed Root Folder
        var rootFolder = new Folder("Root", "Root folder");
        await context.Folders.AddAsync(rootFolder);
        await context.SaveChangesAsync();
    }
}
