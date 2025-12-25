using Microsoft.EntityFrameworkCore;

namespace UserDatabaseTask
{
    internal class ApplicationDbContext : DbContext
    {


        public DbSet<User> Users { get; set; }
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {

            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=.;Database=UserDBTask;TrustServerCertificate=True;Trusted_Connection=True;");


        }
    
    }
}
