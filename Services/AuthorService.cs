using Library.Models;
using Library.Repositories;

namespace Library.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _repository;

        public AuthorService(IAuthorRepository repository)
        {
            _repository = repository;
        }

        public Task<List<Author>> GetAllAsync() => _repository.GetAllAsync();

        public Task<Author?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);

        public async Task<Author> CreateAsync(Author author)
        {
            await _repository.AddAsync(author);
            return author;
        }

        public async Task<bool> UpdateAsync(int id, Author updatedAuthor)
        {
            var existingAuthor = await _repository.GetByIdAsync(id);
            if (existingAuthor is null) return false;

            existingAuthor.Name = updatedAuthor.Name;
            existingAuthor.DateOfBirth = updatedAuthor.DateOfBirth;

            await _repository.UpdateAsync(existingAuthor);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existingAuthor = await _repository.GetByIdAsync(id);
            if (existingAuthor is null) return false;

            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
