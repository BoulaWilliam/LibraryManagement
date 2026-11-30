
using LibraryManagement.Business.Interfaces;
using LibraryManagement.Data.Contexts;
using LibraryManagement.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Business.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly LibraryContext _context;

        public AuthorService(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Author>> GetAllAsync()
        {
            return await _context.Authors
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Author?> GetByIdAsync(int id)
        {
            return await _context.Authors
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task AddAuthorAsync(Author author)
        {
            await _context.Authors.AddAsync(author);

            await _context.SaveChangesAsync();
        }

        public async Task UpdateAuthorAsync(
            int id,
            string? name,
            string? biography)
        {
            var author = await _context.Authors.FindAsync(id);

            if (author == null)
                throw new KeyNotFoundException("Author not found.");

            author.Update(name, biography);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAuthorAsync(int id)
        {
            var author = await _context.Authors.FindAsync(id);

            if (author == null)
                throw new KeyNotFoundException("Author not found.");

            bool hasBooks = await _context.Books
                .AnyAsync(b => b.AuthorId == id);

            if (hasBooks)
                throw new InvalidOperationException(
                    "Cannot delete an author who has associated books.");

            _context.Authors.Remove(author);

            await _context.SaveChangesAsync();
        }

        public async Task<Author?> GetAuthorWithBooksAsync(int id)
        {
            return await _context.Authors
                .AsNoTracking()
                .Include(a => a.Books)
                .FirstOrDefaultAsync(a => a.Id == id);
        }
    }
}
