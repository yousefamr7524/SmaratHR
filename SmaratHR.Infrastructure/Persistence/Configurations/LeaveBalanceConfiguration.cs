using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmaratHR.Domain.Entities;

namespace SmaratHR.Infrastructure.Persistence.Configurations;

public class LeaveBalanceConfiguration
    : IEntityTypeConfiguration<LeaveBalance>
{
    public void Configure(EntityTypeBuilder<LeaveBalance> builder)
    {
        builder.ToTable("LeaveBalances");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TotalDays)
            .IsRequired();

        builder.Property(x => x.UsedDays)
            .HasDefaultValue(0);

        builder.Property(x => x.RemainingDays)
            .IsRequired();

        builder.HasOne(x => x.Employee)
            .WithMany(x => x.LeaveBalances)
            .HasForeignKey(x => x.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.LeaveType)
            .WithMany(x => x.LeaveBalances)
            .HasForeignKey(x => x.LeaveTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.EmployeeId,
            x.LeaveTypeId
        }).IsUnique();
    }
}