
using LibraryManagement.Business.Interfaces;
using LibraryManagement.Data.Contexts;
using LibraryManagement.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
namespace LibraryManagement.Business.Services
{
    public class BookService : IBookService
    {
        private readonly LibraryContext _context;

        public BookService(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _context.Books
                .AsNoTracking()
                .Include(b => b.Author)
                .Include(b => b.Category)
                .ToListAsync();
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _context.Books
                .AsNoTracking()
                .Include(b => b.Author)
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task AddBookAsync(Book book)
        {
            bool isbnExists = await _context.Books
                .AnyAsync(b => b.ISBN == book.ISBN);

            if (isbnExists)
                throw new InvalidOperationException("ISBN already exists.");

            bool authorExists = await _context.Authors
                .AnyAsync(a => a.Id == book.AuthorId);

            if (!authorExists)
                throw new KeyNotFoundException("Author not found.");

            bool categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == book.CategoryId);

            if (!categoryExists)
                throw new KeyNotFoundException("Category not found.");

            await _context.Books.AddAsync(book);

            await _context.SaveChangesAsync();
        }

        public async Task UpdateBookAsync(
            int id,
            string? title,
            string? isbn,
            int? publishedYear,
            int? authorId,
            int? categoryId)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
                throw new KeyNotFoundException("Book not found.");

            if (isbn != null)
            {
                bool isbnExists = await _context.Books
                    .AnyAsync(b => b.ISBN == isbn && b.Id != id);

                if (isbnExists)
                    throw new InvalidOperationException("ISBN already exists.");
            }

            if (authorId.HasValue)
            {
                bool authorExists = await _context.Authors
                    .AnyAsync(a => a.Id == authorId.Value);

                if (!authorExists)
                    throw new KeyNotFoundException("Author not found.");
            }

            if (categoryId.HasValue)
            {
                bool categoryExists = await _context.Categories
                    .AnyAsync(c => c.Id == categoryId.Value);

                if (!categoryExists)
                    throw new KeyNotFoundException("Category not found.");
            }

            book.Update(title, isbn, publishedYear, authorId, categoryId);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteBookAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
                throw new KeyNotFoundException("Book not found.");

            bool hasBorrowings = await _context.Borrowings
                .AnyAsync(b => b.BookId == id);

            if (hasBorrowings)
                throw new InvalidOperationException(
                    "Cannot delete a book that has borrowing records.");

            _context.Books.Remove(book);

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Book>> SearchByTitleAsync(string title)
        {
            return await _context.Books
                .AsNoTracking()
                .Include(b => b.Author)
                .Include(b => b.Category)
                .Where(b => b.Title.Contains(title))
                .ToListAsync();
        }

        public async Task<IEnumerable<Book>> GetByAuthorIdAsync(int authorId)
        {
            return await _context.Books
                .AsNoTracking()
                .Include(b => b.Author)
                .Include(b => b.Category)
                .Where(b => b.AuthorId == authorId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Book>> GetByCategoryIdAsync(int categoryId)
        {
            return await _context.Books
                .AsNoTracking()
                .Include(b => b.Author)
                .Include(b => b.Category)
                .Where(b => b.CategoryId == categoryId)
                .ToListAsync();
        }
    }
}
