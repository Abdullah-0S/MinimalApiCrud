using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using UserAuth.models;

namespace UserAuth.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public AppDbContext(DbContextOptions<AppDbContext> options ): base(options)
        {
            
        }
    }
}