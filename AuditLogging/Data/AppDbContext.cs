using AuditLogging.Entity;
using Microsoft.EntityFrameworkCore;

namespace AuditLogging.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<User> Users { get; set;  }
        protected AppDbContext()
        {
        }
    }
}
