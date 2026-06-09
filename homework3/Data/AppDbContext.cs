using homework3.Models;
using Microsoft.EntityFrameworkCore;

namespace homework3.Data;

public class AppDbContext : DbContext
{
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Developer> Developers => Set<Developer>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=app.db");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>()
            .HasMany(department => department.Developers)
            .WithOne(developer => developer.Department)
            .HasForeignKey(developer => developer.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
