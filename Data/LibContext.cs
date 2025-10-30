using Library.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.Data
{
    public class LibContext : DbContext
    {
        public LibContext(DbContextOptions<LibContext> options) : base(options) { }

        public DbSet<Author> Authors { get; set; } = null!;
        public DbSet<Book> Books { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Author>().HasData(
                new Author { Id = 1, Name = "Haruki Murakami", DateOfBirth = new DateTime(1949, 1, 12) },
                new Author { Id = 2, Name = "Agatha Christie", DateOfBirth = new DateTime(1890, 9, 15) }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Norwegian Wood", PublishedYear = 1987, AuthorId = 1 },
                new Book { Id = 2, Title = "The ABC Murders", PublishedYear = 1936, AuthorId = 2 }
            );
        }
    }
}
