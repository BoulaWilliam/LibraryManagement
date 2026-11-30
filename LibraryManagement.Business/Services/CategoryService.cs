
using LibraryManagement.Business.Interfaces;
using LibraryManagement.Data.Contexts;
using LibraryManagement.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Business.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly LibraryContext _context;

        public CategoryService(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task AddCategoryAsync(Category category)
        {
            await _context.Categories.AddAsync(category);

            await _context.SaveChangesAsync();
        }

        public async Task UpdateCategoryAsync(
            int id,
            string? name,
            string? description)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
                throw new KeyNotFoundException("Category not found.");

            category.Update(name, description);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteCategoryAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
                throw new KeyNotFoundException("Category not found.");

            bool hasBooks = await _context.Books
                .AnyAsync(b => b.CategoryId == id);

            if (hasBooks)
                throw new InvalidOperationException(
                    "Cannot delete a category that has associated books.");

            _context.Categories.Remove(category);

            await _context.SaveChangesAsync();
        }

        public async Task<Category?> GetCategoryWithBooksAsync(int id)
        {
            return await _context.Categories
                .AsNoTracking()
                .Include(c => c.Books)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
