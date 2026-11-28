namespace LibraryManagement.Data.Entities
{
    public class Book
    {
        public int Id { get; private set; }

        public string Title { get; private set; } = string.Empty;

        public string ISBN { get; private set; } = string.Empty;

        public int PublishedYear { get; private set; }

        public int Quantity { get; private set; }

        //-----------------------------------------
        public int AuthorId { get; private set; }

        public Author Author { get; private set; } = null!;

        public int CategoryId { get; private set; }
        public Category Category { get; private set; } = null!;

        public ICollection<Borrowing> Borrowings { get; private set; } = new HashSet<Borrowing>();

        private Book() { }

        public Book(string title, string isbn, int publishedYear,
            int quantity, int authorId, int categoryId)
        {
            Title = title;
            ISBN = isbn;
            PublishedYear = publishedYear;
            Quantity = quantity;
            AuthorId = authorId;
            CategoryId = categoryId;
        }

        public void Update(
            string? title = null,
            string? isbn = null,
            int? publishedYear = null,
            int? authorId = null,
            int? categoryId = null)
        {
            if (title is not null)
                Title = title;

            if (isbn is not null)
                ISBN = isbn;

            if (publishedYear.HasValue)
                PublishedYear = publishedYear.Value;

            if (authorId.HasValue)
                AuthorId = authorId.Value;

            if (categoryId.HasValue)
                CategoryId = categoryId.Value;
        }

        public void DecreaseQuantity()
        {
            if (Quantity <= 0)
                throw new InvalidOperationException("Book is not available.");

            Quantity--;
        }
        public void IncreaseQuantity()
        {
            Quantity++;
        }
    }

}
