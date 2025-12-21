using Microsoft.EntityFrameworkCore;

namespace DemoProjectForReact_Day004.Model
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
 
    }
}

