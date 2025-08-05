using Jwt.Entities;
using Microsoft.EntityFrameworkCore;

namespace Jwt.DbContext
{
    public class AppDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<UserEntity> Users { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Jwt.Entities.UserEntity>().ToTable("Users");
            modelBuilder.Entity<Jwt.Entities.UserEntity>().HasKey(u => u.Id);
            modelBuilder.Entity<Jwt.Entities.UserEntity>().Property(u => u.Email).IsRequired();
            modelBuilder.Entity<Jwt.Entities.UserEntity>().Property(u => u.Password).IsRequired();
        }
    }
}
