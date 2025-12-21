using Microsoft.EntityFrameworkCore;

namespace ASP_NET_EFDEMO_DAY_003.Models
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options) 
        { 
        }
        // Dbset properties map to table in the datebase

        public DbSet<Blog> Blogs { get; set; }
        public DbSet<Post> Posts { get; set; }
    }
}
