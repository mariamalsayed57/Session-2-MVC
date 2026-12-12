using GymManagmentSystem.Contexts;
using GymManagmentSystem.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem
{
    public static class ProgramExtensions
    {
        public static async Task MigrateAndSeedingDatabase(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymdbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();

            if (pendingMigrations.Any())
            {
                logger.LogInformation("Apply {Count} Migration", pendingMigrations.Count());
                await dbContext.Database.MigrateAsync();
            }

            var path = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");

            await GymDataSeeding.SeedAsync(dbContext, path, logger);
        }
    }
}
