using DockerBasicAssignment.Models;
using Microsoft.EntityFrameworkCore;

namespace DockerBasicAssignment.Database
{
    public class ProductDbContext : DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options)
        {

        }

        public DbSet<Product> Products { get; set; }
    }
}
