using CrudOperations.Models;
using Microsoft.EntityFrameworkCore;

namespace CrudOperations.Data
{
    public class AppDbContext : DbContext { public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { } 
        public DbSet<Employee> Employees => Set<Employee>(); 
        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            modelBuilder.Entity<Employee>().HasIndex(e => e.Email).IsUnique(); 
            modelBuilder.Entity<Employee>().Property(e => e.Name).HasMaxLength(100); 
            modelBuilder.Entity<Employee>().Property(e => e.Email).HasMaxLength(150); 
            modelBuilder.Entity<Employee>().Property(e => e.Phone).HasMaxLength(20); 
        }
    }
}
