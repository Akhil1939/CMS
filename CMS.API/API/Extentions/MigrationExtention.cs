using CMS.Repository.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CMS.API.Extentions;

public static class MigrationExtention
{
    public static WebApplication MigrateDatabase(this WebApplication app)
    {
        using (var scope = app.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            try
            {
                dbContext.Database.Migrate();
                Console.WriteLine("Database migrated successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while migrating database: {ex.Message}");
            }
        }

        return app;
    }
}
