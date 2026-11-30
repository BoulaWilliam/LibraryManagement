
namespace LibraryManagement.Data.Entities
{
    public class Borrowing
    {
        public int Id { get; private set; }

        public int BookId { get; private set; }

        public DateTime BorrowDate { get; private set; }

        public DateTime DueDate { get; private set; }

        public DateTime? ReturnDate { get; private set; }

        public Book Book { get; private set; } = null!;

        private Borrowing() { }

        public Borrowing(int bookId, DateTime borrowDate, DateTime dueDate)
        {
            if (bookId <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(bookId),
                    "Book ID must be greater than zero.");

            if (dueDate <= borrowDate)
                throw new ArgumentException(
                    "Due date must be after borrow date.");

            BookId = bookId;
            BorrowDate = borrowDate;
            DueDate = dueDate;
        }

        public void ReturnBook(DateTime returnDate)
        {
            if (ReturnDate.HasValue)
                throw new InvalidOperationException(
                    "This book has already been returned.");

            if (returnDate < BorrowDate)
                throw new ArgumentException(
                    "Return date cannot be before borrow date.");

            ReturnDate = returnDate;
        }
    }
}
