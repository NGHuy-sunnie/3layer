using DAL.moder;
using Microsoft.EntityFrameworkCore;

namespace DAL.models
{
    public class AppDBContext : DbContext
    {
        public AppDBContext()
        {
        }

        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }

        public DbSet<Students> Student { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=localhost\\SQLEXPRESS03;" +
                    "Database=3Layer;" +
                    "Trusted_Connection=True;TrustServerCertificate=True;"
                );
            }
        }
    }
}