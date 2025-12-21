using Microsoft.EntityFrameworkCore;

namespace Task_Students_API_Day003.Model
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) 
        {
        }  
        public DbSet<Student> Students { get; set; }
    }
}
