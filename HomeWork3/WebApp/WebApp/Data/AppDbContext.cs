using Microsoft.EntityFrameworkCore;
using WebApp.Data.Entities;

namespace WebApp.Data
{
    public sealed class AppDbContext(DbContextOptions<AppDbContext> dbContextOptions) 
        : DbContext(dbContextOptions)
    {
        public DbSet<User> Users { get; init; }
        public DbSet<Article> Articles { get; init; }
        public DbSet<Comment> Comments { get; init; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
            => modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
    }
}
