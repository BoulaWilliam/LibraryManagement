
using LibraryManagement.Data.Entities;

namespace LibraryManagement.Business.Interfaces
{
    public interface IBookService
    {
        Task<IEnumerable<Book>> GetAllAsync();

        Task<Book?> GetByIdAsync(int id);

        Task AddBookAsync(Book book);

        Task UpdateBookAsync(
            int id,
            string? title,
            string? isbn,
            int? publishedYear,
            int? authorId,
            int? categoryId);

        Task DeleteBookAsync(int id);

        Task<IEnumerable<Book>> SearchByTitleAsync(string title);

        Task<IEnumerable<Book>> GetByAuthorIdAsync(int authorId);

        Task<IEnumerable<Book>> GetByCategoryIdAsync(int categoryId);
    }
}
