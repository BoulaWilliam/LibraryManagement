
using LibraryManagement.Data.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.APS.Extensions
{
    public static class DatabaseExtensions
    {
        public static async Task ApplyMigrationsAsync(
            this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var services = scope.ServiceProvider;
            var logger = services.GetRequiredService<ILogger<Program>>();

            try
            {
                var dbContext = services.GetRequiredService<LibraryContext>();

                await dbContext.Database.MigrateAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "An error occurred while applying database migrations.");

                throw;
            }
        }
    }
}
