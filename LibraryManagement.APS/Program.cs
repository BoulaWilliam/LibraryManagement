
using LibraryManagement.APS.Extensions;
using LibraryManagement.APS.MiddleWares;

namespace LibraryManagement.APS
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Register Services
            builder.Services.AddControllers();
            builder.Services.AddApplicationServices(builder.Configuration);

            // API Documentation
            builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Apply Database Migrations
            await app.ApplyMigrationsAsync();

            // Configure Middleware Pipeline
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseMiddleware<ExceptionHandlingMiddleware>();

            app.UseAuthorization();

            app.MapControllers();

            await app.RunAsync();
        }
    }
}
