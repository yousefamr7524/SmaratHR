using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmaratHR.Domain.Entities;

namespace SmaratHR.Infrastructure.Persistence.Configurations;

public class SalaryStructureConfiguration
    : IEntityTypeConfiguration<SalaryStructure>
{
    public void Configure(
        EntityTypeBuilder<SalaryStructure> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .HasMaxLength(150)
            .IsRequired();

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
    }
}