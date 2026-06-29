using Microsoft.EntityFrameworkCore;
using MyFirstUnitTestProject.Models;

namespace MyFirstUnitTestProject.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
                
        }

        public DbSet<Products> Products { get; set; }
    }
}
