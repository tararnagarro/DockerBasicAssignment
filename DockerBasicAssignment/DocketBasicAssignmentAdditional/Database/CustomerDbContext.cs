using DocketBasicAssignmentAdditional.Models;
using Microsoft.EntityFrameworkCore;

namespace DocketBasicAssignmentAdditional.Database
{
    public class CustomerDbContext : DbContext
    {
        public CustomerDbContext(DbContextOptions<CustomerDbContext> options): base(options)
        {
            
        }

        public DbSet<Customer> Customers { get; set; }  
    }
}
