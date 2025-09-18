using CrudApi.Entity;
using Microsoft.EntityFrameworkCore;


namespace CrudApi.Data
{
    public class AppDbContext : DbContext

    {
        // Data/ApplicationDbContext.cs

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();
       

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

           
        }
    }
}
