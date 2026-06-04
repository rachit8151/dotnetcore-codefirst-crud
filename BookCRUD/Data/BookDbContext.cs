using Microsoft.EntityFrameworkCore;
using BookCRUD.Models;

namespace BookCRUD.Data
{
	public class BookDbContext : DbContext
	{
		public BookDbContext(DbContextOptions<BookDbContext> options) : base(options)
		{
		}
		public DbSet<Book> Books { get; set; }
	}
}
