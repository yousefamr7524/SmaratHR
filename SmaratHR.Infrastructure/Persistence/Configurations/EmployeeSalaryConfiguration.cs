using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmaratHR.Domain.Entities;

namespace SmaratHR.Infrastructure.Persistence.Configurations;

public class EmployeeSalaryConfiguration
    : IEntityTypeConfiguration<EmployeeSalary>
{
    public void Configure(
        EntityTypeBuilder<EmployeeSalary> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.BasicSalary)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.HousingAllowance)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.TransportationAllowance)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.OtherAllowance)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.InsuranceDeduction)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.TaxDeduction)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);

        builder.HasOne(x => x.Employee)
            .WithMany()
            .HasForeignKey(x => x.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.SalaryStructure)
            .WithMany(x => x.EmployeeSalaries)
            .HasForeignKey(x => x.SalaryStructureId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}