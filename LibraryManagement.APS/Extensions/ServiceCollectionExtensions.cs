
using LibraryManagement.API.Mapping;
using LibraryManagement.Business.Interfaces;
using LibraryManagement.Business.Services;
using LibraryManagement.Data.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.APS.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Database
            services.AddDbContext<LibraryContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection")));

            // Business Services
            services.AddScoped<IBookService, BookService>();
            services.AddScoped<IAuthorService, AuthorService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IBorrowingService, BorrowingService>();

            // AutoMapper
            services.AddAutoMapper(cfg => { }, typeof(MappingProfile));

            return services;
        }
    }
}
