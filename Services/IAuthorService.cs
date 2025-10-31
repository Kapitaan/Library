using Library.Models;

namespace Library.Services
{
    public interface IAuthorService
    {
        Task<List<Author>> GetAllAsync();
        Task<Author?> GetByIdAsync(int id);
        Task<Author> CreateAsync(Author author);
        Task<bool> UpdateAsync(int id, Author author);
        Task<bool> DeleteAsync(int id);
    }
}