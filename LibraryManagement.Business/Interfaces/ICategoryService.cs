
using LibraryManagement.Data.Entities;

namespace LibraryManagement.Business.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task AddCategoryAsync(Category category);
        Task UpdateCategoryAsync(int id,string? name,string? description);
        Task DeleteCategoryAsync(int id);
        Task<Category?> GetCategoryWithBooksAsync(int id);
    }
}
