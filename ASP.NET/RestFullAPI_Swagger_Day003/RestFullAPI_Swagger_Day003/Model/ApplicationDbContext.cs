using Microsoft.EntityFrameworkCore;

namespace RestFullAPI_Swagger_Day003.Model
{
    public class ApplicationDbContext : DbContext

    {
        public  ApplicationDbContext (DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
    }
}
