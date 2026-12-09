using BulkyBook.Models;
using Microsoft.EntityFrameworkCore;

namespace BulkyBook.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // This property represents the Categories table in the database. It allows you to perform CRUD operations on Category entities.
        public DbSet<Category> Categories { get; set; }
    }
}