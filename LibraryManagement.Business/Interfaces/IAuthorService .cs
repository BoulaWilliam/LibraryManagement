
using LibraryManagement.Data.Entities;

namespace LibraryManagement.Business.Interfaces
{
    public interface IAuthorService
    {
        Task<IEnumerable<Author>> GetAllAsync();

        Task<Author?> GetByIdAsync(int id);

        Task AddAuthorAsync(Author author);

        Task UpdateAuthorAsync(int id,string? name,string? biography);

        Task DeleteAuthorAsync(int id);

        Task<Author?> GetAuthorWithBooksAsync(int id);
    }
}
