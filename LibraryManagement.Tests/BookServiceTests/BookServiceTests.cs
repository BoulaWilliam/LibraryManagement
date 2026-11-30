
using LibraryManagement.Business.Services;
using LibraryManagement.Data.Contexts;
using LibraryManagement.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Tests.BookServiceTests
{
    public class BookServiceTests
    {
        // Helper: Create a new InMemory Database
        private static LibraryContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<LibraryContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new LibraryContext(options);
        }

        // Helper: Create Author and Category
        private static async Task<(Author, Category)> CreateDependenciesAsync(
            LibraryContext context)
        {
            var author = new Author("Robert C. Martin", "Software engineer");
            var category = new Category("Programming", "Programming books");

            await context.Authors.AddAsync(author);
            await context.Categories.AddAsync(category);

            await context.SaveChangesAsync();

            return (author, category);
        }

        // Helper: Create and save a Book
        private static async Task<Book> CreateBookAsync(
            LibraryContext context,
            Author author,
            Category category,
            string title = "Clean Code",
            string isbn = "111111",
            int publishedYear = 2008,
            int quantity = 5)
        {
            var book = new Book(
                title,
                isbn,
                publishedYear,
                quantity,
                author.Id,
                category.Id);

            await context.Books.AddAsync(book);
            await context.SaveChangesAsync();

            return book;
        }

        // =====================================================
        // GET ALL
        // =====================================================

        [Fact]
        public async Task GetAllAsync_ReturnsAllBooks()
        {
            // Arrange
            await using var context = CreateContext();

            var (author, category) =
                await CreateDependenciesAsync(context);

            await CreateBookAsync(context, author, category);

            await CreateBookAsync(
                context,
                author,
                category,
                "Clean Architecture",
                "222222",
                2017,
                3);

            var bookService = new BookService(context);

            // Act
            var result = await bookService.GetAllAsync();

            // Assert
            Assert.Equal(2, result.Count());

            Assert.All(result, book =>
            {
                Assert.NotNull(book.Author);
                Assert.NotNull(book.Category);
            });
        }

        // =====================================================
        // GET BY ID
        // =====================================================

        [Fact]
        public async Task GetByIdAsync_ReturnsBook_WhenBookExists()
        {
            // Arrange
            await using var context = CreateContext();

            var (author, category) =
                await CreateDependenciesAsync(context);

            var book = await CreateBookAsync(
                context, author, category);

            var bookService = new BookService(context);

            // Act
            var result = await bookService.GetByIdAsync(book.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Clean Code", result.Title);
            Assert.Equal("111111", result.ISBN);
            Assert.NotNull(result.Author);
            Assert.NotNull(result.Category);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsNull_WhenBookDoesNotExist()
        {
            // Arrange
            await using var context = CreateContext();

            var bookService = new BookService(context);

            // Act
            var result = await bookService.GetByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        // =====================================================
        // ADD BOOK
        // =====================================================

        [Fact]
        public async Task AddBookAsync_AddsBookSuccessfully()
        {
            // Arrange
            await using var context = CreateContext();

            var (author, category) =
                await CreateDependenciesAsync(context);

            var book = new Book(
                "Clean Code",
                "111111",
                2008,
                5,
                author.Id,
                category.Id);

            var bookService = new BookService(context);

            // Act
            await bookService.AddBookAsync(book);

            // Assert
            var result = await context.Books.FirstOrDefaultAsync();

            Assert.NotNull(result);
            Assert.Equal("Clean Code", result.Title);
            Assert.Equal(1, await context.Books.CountAsync());
        }

        [Fact]
        public async Task AddBookAsync_ThrowsException_WhenISBNAlreadyExists()
        {
            // Arrange
            await using var context = CreateContext();

            var (author, category) =
                await CreateDependenciesAsync(context);

            await CreateBookAsync(context, author, category);

            var duplicateBook = new Book(
                "Another Book",
                "111111",
                2020,
                3,
                author.Id,
                category.Id);

            var bookService = new BookService(context);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => bookService.AddBookAsync(duplicateBook));
        }

        [Fact]
        public async Task AddBookAsync_ThrowsException_WhenAuthorDoesNotExist()
        {
            // Arrange
            await using var context = CreateContext();

            var category = new Category(
                "Programming",
                "Programming books");

            await context.Categories.AddAsync(category);
            await context.SaveChangesAsync();

            var book = new Book(
                "Clean Code",
                "111111",
                2008,
                5,
                999,
                category.Id);

            var bookService = new BookService(context);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => bookService.AddBookAsync(book));
        }

        [Fact]
        public async Task AddBookAsync_ThrowsException_WhenCategoryDoesNotExist()
        {
            // Arrange
            await using var context = CreateContext();

            var author = new Author(
                "Robert C. Martin",
                "Software engineer");

            await context.Authors.AddAsync(author);
            await context.SaveChangesAsync();

            var book = new Book(
                "Clean Code",
                "111111",
                2008,
                5,
                author.Id,
                999);

            var bookService = new BookService(context);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => bookService.AddBookAsync(book));
        }

        // =====================================================
        // UPDATE BOOK
        // =====================================================

        [Fact]
        public async Task UpdateBookAsync_UpdatesBookSuccessfully()
        {
            // Arrange
            await using var context = CreateContext();

            var (author, category) =
                await CreateDependenciesAsync(context);

            var book = await CreateBookAsync(
                context, author, category);

            var bookService = new BookService(context);

            // Act
            await bookService.UpdateBookAsync(
                book.Id,
                "Updated Title",
                "333333",
                2020,
                null,
                null);

            // Assert
            var updatedBook = await context.Books.FindAsync(book.Id);

            Assert.NotNull(updatedBook);
            Assert.Equal("Updated Title", updatedBook.Title);
            Assert.Equal("333333", updatedBook.ISBN);
            Assert.Equal(2020, updatedBook.PublishedYear);
        }

        [Fact]
        public async Task UpdateBookAsync_ThrowsException_WhenBookDoesNotExist()
        {
            // Arrange
            await using var context = CreateContext();

            var bookService = new BookService(context);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => bookService.UpdateBookAsync(
                    999,
                    "Updated Title",
                    null,
                    null,
                    null,
                    null));
        }

        [Fact]
        public async Task UpdateBookAsync_ThrowsException_WhenISBNAlreadyExists()
        {
            // Arrange
            await using var context = CreateContext();

            var (author, category) =
                await CreateDependenciesAsync(context);

            var firstBook = await CreateBookAsync(
                context, author, category);

            await CreateBookAsync(
                context,
                author,
                category,
                "Clean Architecture",
                "222222",
                2017,
                3);

            var bookService = new BookService(context);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => bookService.UpdateBookAsync(
                    firstBook.Id,
                    null,
                    "222222",
                    null,
                    null,
                    null));
        }

        // =====================================================
        // DELETE BOOK
        // =====================================================

        [Fact]
        public async Task DeleteBookAsync_DeletesBookSuccessfully()
        {
            // Arrange
            await using var context = CreateContext();

            var (author, category) =
                await CreateDependenciesAsync(context);

            var book = await CreateBookAsync(
                context, author, category);

            var bookService = new BookService(context);

            // Act
            await bookService.DeleteBookAsync(book.Id);

            // Assert
            Assert.Equal(0, await context.Books.CountAsync());
        }

        [Fact]
        public async Task DeleteBookAsync_ThrowsException_WhenBookDoesNotExist()
        {
            // Arrange
            await using var context = CreateContext();

            var bookService = new BookService(context);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => bookService.DeleteBookAsync(999));
        }

        [Fact]
        public async Task DeleteBookAsync_ThrowsException_WhenBookHasBorrowings()
        {
            // Arrange
            await using var context = CreateContext();

            var (author, category) =
                await CreateDependenciesAsync(context);

            var book = await CreateBookAsync(
                context, author, category);

            var borrowing = new Borrowing(
                book.Id,
                DateTime.UtcNow,
                DateTime.UtcNow.AddDays(7));

            await context.Borrowings.AddAsync(borrowing);
            await context.SaveChangesAsync();

            var bookService = new BookService(context);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => bookService.DeleteBookAsync(book.Id));
        }

        // =====================================================
        // SEARCH BY TITLE
        // =====================================================

        [Fact]
        public async Task SearchByTitleAsync_ReturnsMatchingBooks()
        {
            // Arrange
            await using var context = CreateContext();

            var (author, category) =
                await CreateDependenciesAsync(context);

            await CreateBookAsync(
                context, author, category,
                "Clean Code", "111111");

            await CreateBookAsync(
                context, author, category,
                "Clean Architecture", "222222");

            await CreateBookAsync(
                context, author, category,
                "Design Patterns", "333333");

            var bookService = new BookService(context);

            // Act
            var result = await bookService.SearchByTitleAsync("Clean");

            // Assert
            Assert.Equal(2, result.Count());
            Assert.All(result, book =>
                Assert.Contains("Clean", book.Title));
        }

        // =====================================================
        // FILTER BY AUTHOR
        // =====================================================

        [Fact]
        public async Task GetByAuthorIdAsync_ReturnsBooksByAuthor()
        {
            // Arrange
            await using var context = CreateContext();

            var author1 = new Author(
                "Robert C. Martin",
                "Software engineer");

            var author2 = new Author(
                "Martin Fowler",
                "Software engineer");

            var category = new Category(
                "Programming",
                "Programming books");

            await context.Authors.AddRangeAsync(author1, author2);
            await context.Categories.AddAsync(category);
            await context.SaveChangesAsync();

            await CreateBookAsync(
                context, author1, category,
                "Clean Code", "111111");

            await CreateBookAsync(
                context, author1, category,
                "Clean Architecture", "222222");

            await CreateBookAsync(
                context, author2, category,
                "Refactoring", "333333");

            var bookService = new BookService(context);

            // Act
            var result = await bookService.GetByAuthorIdAsync(author1.Id);

            // Assert
            Assert.Equal(2, result.Count());

            Assert.All(result, book =>
                Assert.Equal(author1.Id, book.AuthorId));
        }

        // =====================================================
        // FILTER BY CATEGORY
        // =====================================================

        [Fact]
        public async Task GetByCategoryIdAsync_ReturnsBooksByCategory()
        {
            // Arrange
            await using var context = CreateContext();

            var author = new Author(
                "Robert C. Martin",
                "Software engineer");

            var category1 = new Category(
                "Programming",
                "Programming books");

            var category2 = new Category(
                "Databases",
                "Database books");

            await context.Authors.AddAsync(author);
            await context.Categories.AddRangeAsync(category1, category2);
            await context.SaveChangesAsync();

            await CreateBookAsync(
                context, author, category1,
                "Clean Code", "111111");

            await CreateBookAsync(
                context, author, category1,
                "Clean Architecture", "222222");

            await CreateBookAsync(
                context, author, category2,
                "SQL Fundamentals", "333333");

            var bookService = new BookService(context);

            // Act
            var result = await bookService.GetByCategoryIdAsync(category1.Id);

            // Assert
            Assert.Equal(2, result.Count());

            Assert.All(result, book =>
                Assert.Equal(category1.Id, book.CategoryId));
        }


        // =====================================================
        // BOOK ENTITY VALIDATION
        // =====================================================

        // Constructor Validation

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Constructor_ThrowsException_WhenTitleIsInvalid(string title)
        {
            Assert.Throws<ArgumentException>(() =>
                new Book(title, "111111", 2008, 5, 1, 1));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Constructor_ThrowsException_WhenISBNIsInvalid(string isbn)
        {
            Assert.Throws<ArgumentException>(() =>
                new Book("Clean Code", isbn, 2008, 5, 1, 1));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(3000)]
        public void Constructor_ThrowsException_WhenPublishedYearIsInvalid(int year)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new Book("Clean Code", "111111", year, 5, 1, 1));
        }

        [Fact]
        public void Constructor_ThrowsException_WhenQuantityIsNegative()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new Book("Clean Code", "111111", 2008, -1, 1, 1));
        }

        [Fact]
        public void Constructor_AllowsZeroQuantity()
        {
            var book = new Book("Clean Code", "111111", 2008, 0, 1, 1);

            Assert.Equal(0, book.Quantity);
        }

        [Fact]
        public void Constructor_ThrowsException_WhenAuthorIdIsInvalid()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new Book("Clean Code", "111111", 2008, 5, 0, 1));
        }

        [Fact]
        public void Constructor_ThrowsException_WhenCategoryIdIsInvalid()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new Book("Clean Code", "111111", 2008, 5, 1, 0));
        }

        [Fact]
        public void Constructor_TrimsTitleAndISBN()
        {
            var book = new Book("  Clean Code  ", "  111111  ", 2008, 5, 1, 1);

            Assert.Equal("Clean Code", book.Title);
            Assert.Equal("111111", book.ISBN);
        }

        // Update Validation

        [Fact]
        public void Update_ThrowsException_WhenTitleIsEmpty()
        {
            var book = new Book("Clean Code", "111111", 2008, 5, 1, 1);

            Assert.Throws<ArgumentException>(() => book.Update(title: ""));
        }

        [Fact]
        public void Update_ThrowsException_WhenISBNIsEmpty()
        {
            var book = new Book("Clean Code", "111111", 2008, 5, 1, 1);

            Assert.Throws<ArgumentException>(() => book.Update(isbn: "   "));
        }

        [Fact]
        public void Update_ThrowsException_WhenPublishedYearIsInvalid()
        {
            var book = new Book("Clean Code", "111111", 2008, 5, 1, 1);

            Assert.Throws<ArgumentOutOfRangeException>(() =>
                book.Update(publishedYear: -1));
        }

        [Fact]
        public void Update_ThrowsException_WhenAuthorIdIsInvalid()
        {
            var book = new Book("Clean Code", "111111", 2008, 5, 1, 1);

            Assert.Throws<ArgumentOutOfRangeException>(() =>
                book.Update(authorId: 0));
        }

        [Fact]
        public void Update_ThrowsException_WhenCategoryIdIsInvalid()
        {
            var book = new Book("Clean Code", "111111", 2008, 5, 1, 1);

            Assert.Throws<ArgumentOutOfRangeException>(() =>
                book.Update(categoryId: -1));
        }

        [Fact]
        public void Update_UpdatesBookSuccessfully()
        {
            var book = new Book("Clean Code", "111111", 2008, 5, 1, 1);

            book.Update("Updated Title", "222222", 2020);

            Assert.Equal("Updated Title", book.Title);
            Assert.Equal("222222", book.ISBN);
            Assert.Equal(2020, book.PublishedYear);
        }
    }
}
