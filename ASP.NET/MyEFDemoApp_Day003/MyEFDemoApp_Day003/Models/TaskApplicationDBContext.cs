using Microsoft.EntityFrameworkCore;

namespace MyEFDemoApp_Day003.Models
{
    public class TaskApplicationDBContext : DbContext
    {
       public TaskApplicationDBContext(DbContextOptions<TaskApplicationDBContext> options) : base(options) 
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
    }
}
