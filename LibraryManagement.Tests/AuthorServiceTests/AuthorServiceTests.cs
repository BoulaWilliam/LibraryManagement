
using LibraryManagement.Business.Services;
using LibraryManagement.Data.Contexts;
using LibraryManagement.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Tests.AuthorServiceTests
{
    public class AuthorServiceTests
    {
        // Helper: Create a new InMemory Database
        private static LibraryContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<LibraryContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new LibraryContext(options);
        }

        // Helper: Create and save an Author
        private static async Task<Author> CreateAuthorAsync(
            LibraryContext context,
            string name = "Robert C. Martin",
            string biography = "Software engineer")
        {
            var author = new Author(name, biography);

            await context.Authors.AddAsync(author);
            await context.SaveChangesAsync();

            return author;
        }

        // Helper: Create and save a Category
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

        // Helper: Create and save a Book
        private static async Task<Book> CreateBookAsync(
            LibraryContext context,
            Author author,
            Category category,
            string title = "Clean Code",
            string isbn = "111111")
        {
            var book = new Book(
                title,
                isbn,
                2008,
                5,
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
        public async Task GetAllAsync_ReturnsAllAuthors()
        {
            // Arrange
            await using var context = CreateContext();

            await CreateAuthorAsync(context);

            await CreateAuthorAsync(
                context,
                "Martin Fowler",
                "Software developer");

            var authorService = new AuthorService(context);

            // Act
            var result = await authorService.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        // =====================================================
        // GET BY ID
        // =====================================================

        [Fact]
        public async Task GetByIdAsync_ReturnsAuthor_WhenAuthorExists()
        {
            // Arrange
            await using var context = CreateContext();

            var author = await CreateAuthorAsync(context);

            var authorService = new AuthorService(context);

            // Act
            var result = await authorService.GetByIdAsync(author.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Robert C. Martin", result.Name);
            Assert.Equal("Software engineer", result.Biography);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsNull_WhenAuthorDoesNotExist()
        {
            // Arrange
            await using var context = CreateContext();

            var authorService = new AuthorService(context);

            // Act
            var result = await authorService.GetByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        // =====================================================
        // ADD AUTHOR
        // =====================================================

        [Fact]
        public async Task AddAuthorAsync_AddsAuthorSuccessfully()
        {
            // Arrange
            await using var context = CreateContext();

            var author = new Author(
                "Robert C. Martin",
                "Software engineer");

            var authorService = new AuthorService(context);

            // Act
            await authorService.AddAuthorAsync(author);

            // Assert
            var result = await context.Authors.FirstOrDefaultAsync();

            Assert.NotNull(result);
            Assert.Equal("Robert C. Martin", result.Name);
            Assert.Equal(1, await context.Authors.CountAsync());
        }

        // =====================================================
        // UPDATE AUTHOR
        // =====================================================

        [Fact]
        public async Task UpdateAuthorAsync_UpdatesAuthorSuccessfully()
        {
            // Arrange
            await using var context = CreateContext();

            var author = await CreateAuthorAsync(context);

            var authorService = new AuthorService(context);

            // Act
            await authorService.UpdateAuthorAsync(
                author.Id,
                "Updated Name",
                "Updated Biography");

            // Assert
            var updatedAuthor =
                await context.Authors.FindAsync(author.Id);

            Assert.NotNull(updatedAuthor);
            Assert.Equal("Updated Name", updatedAuthor.Name);
            Assert.Equal("Updated Biography", updatedAuthor.Biography);
        }

        [Fact]
        public async Task UpdateAuthorAsync_ThrowsException_WhenAuthorDoesNotExist()
        {
            // Arrange
            await using var context = CreateContext();

            var authorService = new AuthorService(context);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(
                () => authorService.UpdateAuthorAsync(
                    999,
                    "Updated Name",
                    "Updated Biography"));
        }

        // =====================================================
        // DELETE AUTHOR
        // =====================================================

        [Fact]
        public async Task DeleteAuthorAsync_DeletesAuthorSuccessfully()
        {
            // Arrange
            await using var context = CreateContext();

            var author = await CreateAuthorAsync(context);

            var authorService = new AuthorService(context);

            // Act
            await authorService.DeleteAuthorAsync(author.Id);

            // Assert
            Assert.Equal(0, await context.Authors.CountAsync());
        }

        [Fact]
        public async Task DeleteAuthorAsync_ThrowsException_WhenAuthorDoesNotExist()
        {
            // Arrange
            await using var context = CreateContext();

            var authorService = new AuthorService(context);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(
                () => authorService.DeleteAuthorAsync(999));
        }

        [Fact]
        public async Task DeleteAuthorAsync_ThrowsException_WhenAuthorHasBooks()
        {
            // Arrange
            await using var context = CreateContext();

            var author = await CreateAuthorAsync(context);
            var category = await CreateCategoryAsync(context);

            await CreateBookAsync(context, author, category);

            var authorService = new AuthorService(context);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(
                () => authorService.DeleteAuthorAsync(author.Id));

            // Verify that the author still exists
            Assert.Equal(1, await context.Authors.CountAsync());
        }

        // =====================================================
        // GET AUTHOR WITH BOOKS
        // =====================================================

        [Fact]
        public async Task GetAuthorWithBooksAsync_ReturnsAuthorWithBooks()
        {
            // Arrange
            await using var context = CreateContext();

            var author = await CreateAuthorAsync(context);
            var category = await CreateCategoryAsync(context);

            await CreateBookAsync(
                context,
                author,
                category,
                "Clean Code",
                "111111");

            await CreateBookAsync(
                context,
                author,
                category,
                "Clean Architecture",
                "222222");

            var authorService = new AuthorService(context);

            // Act
            var result =
                await authorService.GetAuthorWithBooksAsync(author.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Robert C. Martin", result.Name);
            Assert.Equal(2, result.Books.Count);
        }

        [Fact]
        public async Task GetAuthorWithBooksAsync_ReturnsNull_WhenAuthorDoesNotExist()
        {
            // Arrange
            await using var context = CreateContext();

            var authorService = new AuthorService(context);

            // Act
            var result =
                await authorService.GetAuthorWithBooksAsync(999);

            // Assert
            Assert.Null(result);
        }
    }
}
