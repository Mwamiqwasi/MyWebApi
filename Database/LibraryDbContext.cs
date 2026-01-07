using Microsoft.EntityFrameworkCore;
using MyWebApi.Database.Entities;

namespace MyWebApi.Database
{
    public class LibraryDbContext:DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
    }
}
