
using LibraryManagement.Data.Entities;
namespace LibraryManagement.Business.Interfaces
{
    public interface IBorrowingService
    {
        Task BorrowBookAsync(int bookId, DateTime dueDate);

        Task ReturnBookAsync(int borrowingId);

        Task<IEnumerable<Borrowing>> GetAllBorrowedBooksAsync();

        Task<IEnumerable<Borrowing>> GetOverdueBooksAsync();
    }
}
