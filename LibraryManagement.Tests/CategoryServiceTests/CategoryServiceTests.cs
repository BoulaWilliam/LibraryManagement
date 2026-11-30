
using LibraryManagement.Business.Services;
using LibraryManagement.Data.Contexts;
using LibraryManagement.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Tests.CategoryServiceTests
{
    public class CategoryServiceTests
    {
        // Helper: Create a new InMemory Database
        private static LibraryContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<LibraryContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new LibraryContext(options);
        }

        // Helper: Create and save a Category
        private static async Task<Category> CreateCategoryAsync(
            LibraryContext context,
            string name = "Programming",
            string description = "Programming books")
        {
            var category = new Category(name, description);

            await context.Categories.AddAsync(category);
            await context.SaveChangesAsync();

            return category;
        }

        // Helper: Create and save an Author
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
        public async Task GetAllAsync_ReturnsAllCategories()
        {
            // Arrange
            await using var context = CreateContext();

            await CreateCategoryAsync(context);

            await CreateCategoryAsync(
                context,
                "Software Design",
                "Software design books");

            var categoryService = new CategoryService(context);

            // Act
            var result = await categoryService.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        // =====================================================
        // GET BY ID
        // =====================================================

        [Fact]
        public async Task GetByIdAsync_ReturnsCategory_WhenCategoryExists()
        {
            // Arrange
            await using var context = CreateContext();

            var category = await CreateCategoryAsync(context);

            var categoryService = new CategoryService(context);

            // Act
            var result = await categoryService.GetByIdAsync(category.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Programming", result.Name);
            Assert.Equal("Programming books", result.Description);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsNull_WhenCategoryDoesNotExist()
        {
            // Arrange
            await using var context = CreateContext();

            var categoryService = new CategoryService(context);

            // Act
            var result = await categoryService.GetByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        // =====================================================
        // ADD CATEGORY
        // =====================================================

        [Fact]
        public async Task AddCategoryAsync_AddsCategorySuccessfully()
        {
            // Arrange
            await using var context = CreateContext();

            var category = new Category(
                "Programming",
                "Programming books");

            var categoryService = new CategoryService(context);

            // Act
            await categoryService.AddCategoryAsync(category);

            // Assert
            var result = await context.Categories.FirstOrDefaultAsync();

            Assert.NotNull(result);
            Assert.Equal("Programming", result.Name);
            Assert.Equal(1, await context.Categories.CountAsync());
        }

        // =====================================================
        // UPDATE CATEGORY
        // =====================================================

        [Fact]
        public async Task UpdateCategoryAsync_UpdatesCategorySuccessfully()
        {
            // Arrange
            await using var context = CreateContext();

            var category = await CreateCategoryAsync(context);

            var categoryService = new CategoryService(context);

            // Act
            await categoryService.UpdateCategoryAsync(
                category.Id,
                "Updated Category",
                "Updated Description");

            // Assert
            var updatedCategory =
                await context.Categories.FindAsync(category.Id);

            Assert.NotNull(updatedCategory);
            Assert.Equal("Updated Category", updatedCategory.Name);
            Assert.Equal("Updated Description", updatedCategory.Description);
        }

        [Fact]
        public async Task UpdateCategoryAsync_ThrowsKeyNotFoundException_WhenCategoryDoesNotExist()
        {
            // Arrange
            await using var context = CreateContext();

            var categoryService = new CategoryService(context);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => categoryService.UpdateCategoryAsync(
                    999,
                    "Updated Category",
                    "Updated Description"));
        }

        // =====================================================
        // DELETE CATEGORY
        // =====================================================

        [Fact]
        public async Task DeleteCategoryAsync_DeletesCategorySuccessfully()
        {
            // Arrange
            await using var context = CreateContext();

            var category = await CreateCategoryAsync(context);

            var categoryService = new CategoryService(context);

            // Act
            await categoryService.DeleteCategoryAsync(category.Id);

            // Assert
            Assert.Equal(0, await context.Categories.CountAsync());
        }

        [Fact]
        public async Task DeleteCategoryAsync_ThrowsKeyNotFoundException_WhenCategoryDoesNotExist()
        {
            // Arrange
            await using var context = CreateContext();

            var categoryService = new CategoryService(context);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => categoryService.DeleteCategoryAsync(999));
        }

        [Fact]
        public async Task DeleteCategoryAsync_ThrowsInvalidOperationException_WhenCategoryHasBooks()
        {
            // Arrange
            await using var context = CreateContext();

            var category = await CreateCategoryAsync(context);
            var author = await CreateAuthorAsync(context);

            await CreateBookAsync(context, author, category);

            var categoryService = new CategoryService(context);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => categoryService.DeleteCategoryAsync(category.Id));

            // Verify that the category still exists
            Assert.Equal(1, await context.Categories.CountAsync());
        }

        // =====================================================
        // GET CATEGORY WITH BOOKS
        // =====================================================

        [Fact]
        public async Task GetCategoryWithBooksAsync_ReturnsCategoryWithBooks()
        {
            // Arrange
            await using var context = CreateContext();

            var category = await CreateCategoryAsync(context);
            var author = await CreateAuthorAsync(context);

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

            var categoryService = new CategoryService(context);

            // Act
            var result =
                await categoryService.GetCategoryWithBooksAsync(category.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Programming", result.Name);
            Assert.Equal(2, result.Books.Count);
        }

        [Fact]
        public async Task GetCategoryWithBooksAsync_ReturnsNull_WhenCategoryDoesNotExist()
        {
            // Arrange
            await using var context = CreateContext();

            var categoryService = new CategoryService(context);

            // Act
            var result =
                await categoryService.GetCategoryWithBooksAsync(999);

            // Assert
            Assert.Null(result);
        }

        // =====================================================
        // CATEGORY ENTITY VALIDATION
        // =====================================================

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Constructor_ThrowsException_WhenNameIsInvalid(string name)
        {
            Assert.Throws<ArgumentException>(() =>
                new Category(name, "Programming books"));
        }

        [Fact]
        public void Constructor_TrimsNameAndDescription()
        {
            var category = new Category(
                "  Programming  ",
                "  Programming books  ");

            Assert.Equal("Programming", category.Name);
            Assert.Equal("Programming books", category.Description);
        }

        [Fact]
        public void Constructor_AllowsEmptyDescription()
        {
            var category = new Category("Programming");

            Assert.Equal(string.Empty, category.Description);
        }

        [Fact]
        public void Update_ThrowsException_WhenNameIsInvalid()
        {
            var category = new Category("Programming", "Programming books");

            Assert.Throws<ArgumentException>(() =>
                category.Update(name: "   "));
        }

        [Fact]
        public void Update_UpdatesCategorySuccessfully()
        {
            var category = new Category("Programming", "Programming books");

            category.Update(
                name: "Databases",
                description: "Database books");

            Assert.Equal("Databases", category.Name);
            Assert.Equal("Database books", category.Description);
        }

        [Fact]
        public void Update_AllowsEmptyDescription()
        {
            var category = new Category("Programming", "Programming books");

            category.Update(description: "");

            Assert.Equal(string.Empty, category.Description);
        }
    }
}
