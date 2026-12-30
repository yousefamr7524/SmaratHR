using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmaratHR.Domain.Entities;
using SmaratHR.Infrastructure.Identity;

namespace SmaratHR.Infrastructure.Persistence.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employees");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.EmployeeCode)
               .IsRequired()
               .HasMaxLength(20);

        builder.HasIndex(x => x.EmployeeCode)
               .IsUnique();

        builder.Property(x => x.FirstName)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(x => x.LastName)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(x => x.Email)
               .IsRequired()
               .HasMaxLength(255);

        builder.HasIndex(x => x.Email)
               .IsUnique();

        builder.Property(x => x.MobileNumber)
               .IsRequired()
               .HasMaxLength(20);

        builder.Property(x => x.Nationality)
               .HasMaxLength(100);

        builder.Property(x => x.Address)
               .HasMaxLength(500);

        builder.Property(x => x.City)
               .HasMaxLength(100);

        builder.Property(x => x.State)
               .HasMaxLength(100);

        builder.Property(x => x.ZipCode)
               .HasMaxLength(20);

        builder.Property(x => x.OfficeLocation)
               .HasMaxLength(200);

        builder.Property(x => x.ProfilePhoto)
               .HasMaxLength(500);

        builder.Property(x => x.Status)
               .HasConversion<int>();

        builder.Property(x => x.EmployeeType)
               .HasConversion<int>();

        builder.Property(x => x.Gender)
               .HasConversion<int>();

        builder.Property(x => x.MaritalStatus)
               .HasConversion<int>();

        builder.Property(x => x.IsDeleted)
               .HasDefaultValue(false);

        builder.HasOne(x => x.Department)
               .WithMany(x => x.employees)
               .HasForeignKey(x => x.DepartmentId)
               .OnDelete(DeleteBehavior.Restrict);

       
        builder.HasOne(x => x.Position)
               .WithMany(x => x.Employees)
               .HasForeignKey(x => x.PositionId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Manager)
               .WithMany(x => x.TeamMembers)
               .HasForeignKey(x => x.ManagerId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
               .WithOne(x => x.Employee)
               .HasForeignKey<Employee>(x => x.ApplicationUserId)
               .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.WorkShift)
    .WithMany(x => x.Employees)
    .HasForeignKey(x => x.WorkShiftId)
    .OnDelete(DeleteBehavior.Restrict);
    }
}