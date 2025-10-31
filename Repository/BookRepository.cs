using Library.Data;
using Library.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly LibContext _context;
        public BookRepository(LibContext context) => _context = context;

        public async Task<List<Book>> GetAllAsync() =>
            await _context.Books.Include(b => b.Author).ToListAsync();

        public async Task<Book?> GetByIdAsync(int id) =>
            await _context.Books.Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.Id == id);

        public async Task AddAsync(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Book book)
        {
            _context.Entry(book).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null) _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }
    }
}