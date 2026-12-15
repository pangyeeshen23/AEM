
using Microsoft.EntityFrameworkCore;
using Test.Database.Entities;

namespace Test.Database
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
            
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Platform> Platforms => Set<Platform>();
        public DbSet<Well> Wells => Set<Well>();
    }
}
