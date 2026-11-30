
using LibraryManagement.Business.Services;
using LibraryManagement.Data.Contexts;
using LibraryManagement.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Tests
{
    public class BorrowingServiceTests
    {
        // Creates a separate InMemory database for each test.
        private static LibraryContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<LibraryContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new LibraryContext(options);
        }

        // Creates and saves an Author.
        private static async Task<Author> CreateAuthorAsync(
            LibraryContext context)
        {
            var author = new Author(
                "Robert C. Martin",
                "Software engineer");

            await context.Authors.AddAsync(author);
            await context.SaveChangesAsync();

            return author;
        }

        // Creates and saves a Category.
        private static async Task<Category> CreateCategoryAsync(
            LibraryContext context)
        {
            var category = new Category(
                "Programming",
                "Programming books");

            await context.Categories.AddAsync(category);
            await context.SaveChangesAsync();

            return category;
        }

        // Creates and saves a Book with its required relationships.
        private static async Task<Book> CreateBookAsync(
            LibraryContext context,
            int quantity = 5)
        {
            var author = await CreateAuthorAsync(context);
            var category = await CreateCategoryAsync(context);

            var book = new Book(
                "Clean Code",
                "111111",
                2008,
                quantity,
                author.Id,
                category.Id);

            await context.Books.AddAsync(book);
            await context.SaveChangesAsync();

            return book;
        }

        // =====================================================
        // BORROW BOOK
        // =====================================================

        [Fact]
        public async Task BorrowBookAsync_BorrowsBookSuccessfully()
        {
            // Arrange
            await using var context = CreateContext();

            var book = await CreateBookAsync(context);
            var service = new BorrowingService(context);

            // Act
            await service.BorrowBookAsync(
                book.Id,
                DateTime.UtcNow.AddDays(7));

            // Assert
            Assert.Equal(1, await context.Borrowings.CountAsync());

            var updatedBook = await context.Books.FindAsync(book.Id);

            Assert.NotNull(updatedBook);
            Assert.Equal(4, updatedBook.Quantity);
        }

        [Fact]
        public async Task BorrowBookAsync_ThrowsKeyNotFoundException_WhenBookDoesNotExist()
        {
            // Arrange
            await using var context = CreateContext();

            var service = new BorrowingService(context);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => service.BorrowBookAsync(
                    999,
                    DateTime.UtcNow.AddDays(7)));
        }

        [Fact]
        public async Task BorrowBookAsync_ThrowsArgumentException_WhenDueDateIsNotInFuture()
        {
            // Arrange
            await using var context = CreateContext();

            var book = await CreateBookAsync(context);
            var service = new BorrowingService(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(
                () => service.BorrowBookAsync(
                    book.Id,
                    DateTime.UtcNow.AddDays(-1)));
        }

        [Fact]
        public async Task BorrowBookAsync_ThrowsInvalidOperationException_WhenQuantityIsZero()
        {
            // Arrange
            await using var context = CreateContext();

            var book = await CreateBookAsync(context, quantity: 0);
            var service = new BorrowingService(context);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.BorrowBookAsync(
                    book.Id,
                    DateTime.UtcNow.AddDays(7)));

            // Verify that no borrowing record was created.
            Assert.Equal(0, await context.Borrowings.CountAsync());
        }

        // =====================================================
        // RETURN BOOK
        // =====================================================

        [Fact]
        public async Task ReturnBookAsync_ReturnsBookSuccessfully()
        {
            // Arrange
            await using var context = CreateContext();

            var book = await CreateBookAsync(context);

            var borrowing = new Borrowing(
                book.Id,
                DateTime.UtcNow.AddDays(-2),
                DateTime.UtcNow.AddDays(5));

            await context.Borrowings.AddAsync(borrowing);
            await context.SaveChangesAsync();

            // Simulate the book having already been borrowed.
            book.DecreaseQuantity();
            await context.SaveChangesAsync();

            var service = new BorrowingService(context);

            // Act
            await service.ReturnBookAsync(borrowing.Id);

            // Assert
            var updatedBorrowing =
                await context.Borrowings.FindAsync(borrowing.Id);

            var updatedBook =
                await context.Books.FindAsync(book.Id);

            Assert.NotNull(updatedBorrowing);
            Assert.NotNull(updatedBook);

            Assert.NotNull(updatedBorrowing.ReturnDate);
            Assert.Equal(5, updatedBook.Quantity);
        }

        [Fact]
        public async Task ReturnBookAsync_ThrowsKeyNotFoundException_WhenBorrowingDoesNotExist()
        {
            // Arrange
            await using var context = CreateContext();

            var service = new BorrowingService(context);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => service.ReturnBookAsync(999));
        }

        [Fact]
        public async Task ReturnBookAsync_ThrowsInvalidOperationException_WhenBookWasAlreadyReturned()
        {
            // Arrange
            await using var context = CreateContext();

            var book = await CreateBookAsync(context);

            var borrowing = new Borrowing(
                book.Id,
                DateTime.UtcNow.AddDays(-5),
                DateTime.UtcNow.AddDays(5));

            borrowing.ReturnBook(DateTime.UtcNow);

            await context.Borrowings.AddAsync(borrowing);
            await context.SaveChangesAsync();

            var service = new BorrowingService(context);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.ReturnBookAsync(borrowing.Id));
        }

        // =====================================================
        // GET ALL BORROWED BOOKS
        // =====================================================

        [Fact]
        public async Task GetAllBorrowedBooksAsync_ReturnsAllBorrowings()
        {
            // Arrange
            await using var context = CreateContext();

            var book = await CreateBookAsync(context);

            var borrowing1 = new Borrowing(
                book.Id,
                DateTime.UtcNow.AddDays(-2),
                DateTime.UtcNow.AddDays(5));

            var borrowing2 = new Borrowing(
                book.Id,
                DateTime.UtcNow.AddDays(-1),
                DateTime.UtcNow.AddDays(6));

            await context.Borrowings.AddRangeAsync(
                borrowing1,
                borrowing2);

            await context.SaveChangesAsync();

            var service = new BorrowingService(context);

            // Act
            var result =
                await service.GetAllBorrowedBooksAsync();

            // Assert
            Assert.Equal(2, result.Count());
            Assert.All(result, borrowing =>
            {
                Assert.NotNull(borrowing.Book);
                Assert.NotNull(borrowing.Book.Author);
            });
        }

        // =====================================================
        // GET OVERDUE BOOKS
        // =====================================================

        [Fact]
        public async Task GetOverdueBooksAsync_ReturnsOnlyOverdueUnreturnedBooks()
        {
            // Arrange
            await using var context = CreateContext();

            var book = await CreateBookAsync(context);

            // Overdue and not returned.
            var overdueBorrowing = new Borrowing(
                book.Id,
                DateTime.UtcNow.AddDays(-10),
                DateTime.UtcNow.AddDays(-2));

            // Not overdue.
            var currentBorrowing = new Borrowing(
                book.Id,
                DateTime.UtcNow,
                DateTime.UtcNow.AddDays(5));

            // Overdue but already returned.
            var returnedBorrowing = new Borrowing(
                book.Id,
                DateTime.UtcNow.AddDays(-10),
                DateTime.UtcNow.AddDays(-2));

            returnedBorrowing.ReturnBook(DateTime.UtcNow);

            await context.Borrowings.AddRangeAsync(
                overdueBorrowing,
                currentBorrowing,
                returnedBorrowing);

            await context.SaveChangesAsync();

            var service = new BorrowingService(context);

            // Act
            var result =
                await service.GetOverdueBooksAsync();

            // Assert
            var overdueList = result.ToList();

            Assert.Single(overdueList);
            Assert.Equal(
                overdueBorrowing.Id,
                overdueList[0].Id);
        }

        // =====================================================
        // BORROWING ENTITY VALIDATION
        // =====================================================

        [Fact]
        public void Constructor_ThrowsException_WhenBookIdIsInvalid()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new Borrowing(0, DateTime.UtcNow, DateTime.UtcNow.AddDays(7)));
        }

        [Fact]
        public void Constructor_ThrowsException_WhenDueDateIsBeforeBorrowDate()
        {
            var borrowDate = DateTime.UtcNow;

            Assert.Throws<ArgumentException>(() =>
                new Borrowing(1, borrowDate, borrowDate.AddDays(-1)));
        }

        [Fact]
        public void Constructor_ThrowsException_WhenDueDateEqualsBorrowDate()
        {
            var borrowDate = DateTime.UtcNow;

            Assert.Throws<ArgumentException>(() =>
                new Borrowing(1, borrowDate, borrowDate));
        }

        [Fact]
        public void Constructor_CreatesBorrowingSuccessfully()
        {
            var borrowDate = DateTime.UtcNow;
            var dueDate = borrowDate.AddDays(7);

            var borrowing = new Borrowing(1, borrowDate, dueDate);

            Assert.Equal(1, borrowing.BookId);
            Assert.Equal(borrowDate, borrowing.BorrowDate);
            Assert.Equal(dueDate, borrowing.DueDate);
            Assert.Null(borrowing.ReturnDate);
        }

        [Fact]
        public void ReturnBook_ThrowsException_WhenReturnDateIsBeforeBorrowDate()
        {
            var borrowDate = DateTime.UtcNow;
            var borrowing = new Borrowing(
                1, borrowDate, borrowDate.AddDays(7));

            Assert.Throws<ArgumentException>(() =>
                borrowing.ReturnBook(borrowDate.AddDays(-1)));
        }

        [Fact]
        public void ReturnBook_ThrowsException_WhenBookAlreadyReturned()
        {
            var borrowDate = DateTime.UtcNow;
            var borrowing = new Borrowing(
                1, borrowDate, borrowDate.AddDays(7));

            borrowing.ReturnBook(borrowDate.AddDays(3));

            Assert.Throws<InvalidOperationException>(() =>
                borrowing.ReturnBook(borrowDate.AddDays(4)));
        }

        [Fact]
        public void ReturnBook_AllowsLateReturn()
        {
            var borrowDate = DateTime.UtcNow;
            var borrowing = new Borrowing(
                1, borrowDate, borrowDate.AddDays(7));

            var returnDate = borrowDate.AddDays(10);

            borrowing.ReturnBook(returnDate);

            Assert.Equal(returnDate, borrowing.ReturnDate);
        }

        [Fact]
        public void ReturnBook_UpdatesReturnDateSuccessfully()
        {
            var borrowDate = DateTime.UtcNow;
            var borrowing = new Borrowing(
                1, borrowDate, borrowDate.AddDays(7));

            var returnDate = borrowDate.AddDays(5);

            borrowing.ReturnBook(returnDate);

            Assert.Equal(returnDate, borrowing.ReturnDate);
        }

    }
}
