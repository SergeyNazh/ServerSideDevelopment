using AppAny.Quartz.EntityFrameworkCore.Migrations;
using AppAny.Quartz.EntityFrameworkCore.Migrations.SQLite;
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
        public DbSet<Role> Roles { get; init; }
        public DbSet<OutboxMessage> OutboxMessages { get; init; }
        public DbSet<Notification> Notifications { get; init; }
        public DbSet<Cache> Caches { get; init; }
        public DbSet<ArticleRequest> ArticleRequests { get; init; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
            modelBuilder.AddQuartz(quartzModelBuilder => quartzModelBuilder.UseSqlite());
        }
    }
}
