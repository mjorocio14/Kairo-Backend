using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Kairo_Backend.Modules.Employees.Models;

namespace Kairo_Backend.Modules.Employees.Data;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employees");

        builder.HasKey(employee => employee.Id);

        builder.Property(employee => employee.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(employee => employee.MiddleName)
            .HasMaxLength(100);

        builder.Property(employee => employee.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(employee => employee.Suffix)
           .HasMaxLength(100);

        builder.Property(employee => employee.Email)
            .IsRequired()
            .HasMaxLength(254);

        builder.HasIndex(employee => employee.Email)
            .IsUnique();

        builder.Property(employee => employee.Position)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(employee => employee.HourlyRate)
            .IsRequired()
            .HasColumnType("decimal(18,2)");
    }
}