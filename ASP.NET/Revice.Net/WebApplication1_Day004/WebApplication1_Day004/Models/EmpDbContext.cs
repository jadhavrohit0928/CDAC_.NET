using Microsoft.EntityFrameworkCore;

namespace WebApplication1_Day004.Models
{
    public class EmpDbContext : DbContext
    {
        public DbSet<Emp> emps { get; set; }
        public EmpDbContext (DbContextOptions options) : base (options)
        {

        }
    }
}
