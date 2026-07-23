using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Kairo_Backend.Shared.Identity;
using Kairo_Backend.Modules.Employees.Models;

namespace Kairo_Backend.Shared.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ApplicationUser>()
            .HasOne(u => u.Employee)
            .WithOne(e => e.User)
            .HasForeignKey<ApplicationUser>(u => u.EmployeeId)
            .IsRequired();

        modelBuilder.Entity<ApplicationUser>()
            .HasIndex(user => user.EmployeeId)
            .IsUnique();

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}