using Asp.NetCoreWithAngular.Model;
using Microsoft.EntityFrameworkCore;

namespace Asp.NetCoreWithAngular.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        { 

        }
        public DbSet<Product> Products { get; set; }
    }
}
