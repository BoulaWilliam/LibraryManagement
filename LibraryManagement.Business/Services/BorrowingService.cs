
using LibraryManagement.Business.Interfaces;
using LibraryManagement.Data.Contexts;
using LibraryManagement.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Business.Services
{
    public class BorrowingService : IBorrowingService
    {
        private readonly LibraryContext _context;

        public BorrowingService(LibraryContext context)
        {
            _context = context;
        }

        public async Task BorrowBookAsync(int bookId, DateTime dueDate)
        {
            var book = await _context.Books
                .FirstOrDefaultAsync(b => b.Id == bookId);

            if (book == null)
                throw new KeyNotFoundException("Book not found.");

            if (dueDate <= DateTime.UtcNow)
                throw new ArgumentException(
                    "Due date must be in the future.");

            book.DecreaseQuantity();

            var borrowing = new Borrowing(
                bookId,
                DateTime.UtcNow,
                dueDate);

            await _context.Borrowings.AddAsync(borrowing);

            await _context.SaveChangesAsync();
        }

        public async Task ReturnBookAsync(int borrowingId)
        {
            var borrowing = await _context.Borrowings
                .Include(b => b.Book)
                .FirstOrDefaultAsync(b => b.Id == borrowingId);

            if (borrowing == null)
                throw new KeyNotFoundException("Borrowing record not found.");

            if (borrowing.ReturnDate.HasValue)
                throw new InvalidOperationException(
                    "This book has already been returned.");

            borrowing.ReturnBook(DateTime.UtcNow);

            borrowing.Book.IncreaseQuantity();

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Borrowing>> GetAllBorrowedBooksAsync()
        {
            return await _context.Borrowings
                .AsNoTracking()
                .Include(b => b.Book)
                    .ThenInclude(book => book.Author)
                .ToListAsync();
        }

        public async Task<IEnumerable<Borrowing>> GetOverdueBooksAsync()
        {
            return await _context.Borrowings
                .AsNoTracking()
                .Include(b => b.Book)
                    .ThenInclude(book => book.Author)
                .Where(b =>
                    b.ReturnDate == null &&
                    b.DueDate < DateTime.UtcNow)
                .ToListAsync();
        }
    }
}
