using BadReads.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BadReads.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }

        // Define your DbSets here, for example:
        // public DbSet<Book> Books { get; set; }
    }
}
