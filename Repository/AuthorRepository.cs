using Library.Data;
using Library.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.Repositories
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly LibContext _context;

        public AuthorRepository(LibContext context)
        {
            _context = context;
        }

        public async Task<List<Author>> GetAllAsync() =>
            await _context.Authors.Include(a => a.Books).ToListAsync();

        public async Task<Author?> GetByIdAsync(int id) =>
            await _context.Authors.Include(a => a.Books)
                .FirstOrDefaultAsync(a => a.Id == id);

        public async Task AddAsync(Author author)
        {
            _context.Authors.Add(author);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Author author)
        {
            _context.Entry(author).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author != null)
            {
                _context.Authors.Remove(author);
                await _context.SaveChangesAsync();
            }
        }
    }
}
