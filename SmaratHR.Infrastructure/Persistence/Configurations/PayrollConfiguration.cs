using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmaratHR.Domain.Entities;

namespace SmaratHR.Infrastructure.Persistence.Configurations;

public class PayrollConfiguration
    : IEntityTypeConfiguration<Payroll>
{
    public void Configure(
        EntityTypeBuilder<Payroll> builder)
    {
        builder.ToTable("Payrolls");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.BasicSalary)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.HousingAllowance)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.TransportationAllowance)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.OtherAllowance)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.OvertimeAmount)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.LateDeduction)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.LeaveDeduction)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.Bonus)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.OtherDeduction)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.InsuranceDeduction)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.TaxDeduction)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.GrossSalary)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.NetSalary)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.Status)
            .HasConversion<int>();

        builder.HasOne(x => x.Employee)
            .WithMany(x => x.Payrolls)
            .HasForeignKey(x => x.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.EmployeeId,
            x.Year,
            x.Month
        }).IsUnique();
    }
}