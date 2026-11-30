
namespace LibraryManagement.Data.Entities
{
    public class Book
    {
        public int Id { get; private set; }

        public string Title { get; private set; } = string.Empty;

        public string ISBN { get; private set; } = string.Empty;

        public int PublishedYear { get; private set; }

        public int Quantity { get; private set; }

        public int AuthorId { get; private set; }

        public Author Author { get; private set; } = null!;

        public int CategoryId { get; private set; }

        public Category Category { get; private set; } = null!;

        public ICollection<Borrowing> Borrowings { get; private set; }
            = new HashSet<Borrowing>();

        private Book() { }

        public Book(
            string title,
            string isbn,
            int publishedYear,
            int quantity,
            int authorId,
            int categoryId)
        {
            SetTitle(title);
            SetISBN(isbn);
            SetPublishedYear(publishedYear);
            SetQuantity(quantity);
            SetAuthorId(authorId);
            SetCategoryId(categoryId);
        }

        public void Update(
            string? title = null,
            string? isbn = null,
            int? publishedYear = null,
            int? authorId = null,
            int? categoryId = null)
        {
            if (title is not null)
                SetTitle(title);

            if (isbn is not null)
                SetISBN(isbn);

            if (publishedYear.HasValue)
                SetPublishedYear(publishedYear.Value);

            if (authorId.HasValue)
                SetAuthorId(authorId.Value);

            if (categoryId.HasValue)
                SetCategoryId(categoryId.Value);
        }

        private void SetTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Book title is required.");

            Title = title.Trim();
        }

        private void SetISBN(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
                throw new ArgumentException("ISBN is required.");

            ISBN = isbn.Trim();
        }

        private void SetPublishedYear(int publishedYear)
        {
            if (publishedYear <= 0 ||
                publishedYear > DateTime.UtcNow.Year)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(publishedYear),
                    "Published year must be a valid year.");
            }

            PublishedYear = publishedYear;
        }

        private void SetQuantity(int quantity)
        {
            if (quantity < 0)
                throw new ArgumentOutOfRangeException(nameof(quantity),
                    "Quantity cannot be negative.");

            Quantity = quantity;
        }

        private void SetAuthorId(int authorId)
        {
            if (authorId <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(authorId),
                    "Author ID must be greater than zero.");

            AuthorId = authorId;
        }

        private void SetCategoryId(int categoryId)
        {
            if (categoryId <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(categoryId),
                    "Category ID must be greater than zero.");

            CategoryId = categoryId;
        }

        public void DecreaseQuantity()
        {
            if (Quantity <= 0)
                throw new InvalidOperationException(
                    "Book is not available.");

            Quantity--;
        }

        public void IncreaseQuantity()
        {
            Quantity = checked(Quantity + 1);
        }
    }
}
