using Library.Models;
using Library.Repositories;

namespace Library.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repository;

        public BookService(IBookRepository repository)
        {
            _repository = repository;
        }

        public Task<List<Book>> GetAllAsync() => _repository.GetAllAsync();

        public Task<Book?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);

        public async Task<Book> CreateAsync(Book book)
        {
            await _repository.AddAsync(book);
            return book;
        }

        public async Task<bool> UpdateAsync(int id, Book updatedBook)
        {
            var existingBook = await _repository.GetByIdAsync(id);
            if (existingBook is null) return false;

            existingBook.Title = updatedBook.Title;
            existingBook.PublishedYear = updatedBook.PublishedYear;
            existingBook.AuthorId = updatedBook.AuthorId;

            await _repository.UpdateAsync(existingBook);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existingBook = await _repository.GetByIdAsync(id);
            if (existingBook is null) return false;

            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
