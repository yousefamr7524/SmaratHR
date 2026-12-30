using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmaratHR.Domain.Entities;

namespace SmaratHR.Infrastructure.Persistence.Configurations;

public class WorkShiftConfiguration
    : IEntityTypeConfiguration<WorkShift>
{
    public void Configure(
        EntityTypeBuilder<WorkShift> builder)
    {
        builder.ToTable("WorkShifts");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.StartTime)
            .IsRequired();

        builder.Property(x => x.EndTime)
            .IsRequired();

        builder.Property(x => x.GracePeriodMinutes)
            .HasDefaultValue(0);

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);

        builder.HasIndex(x => x.Name)
            .IsUnique();

        builder.HasMany(x => x.Employees)
            .WithOne(x => x.WorkShift)
            .HasForeignKey(x => x.WorkShiftId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}