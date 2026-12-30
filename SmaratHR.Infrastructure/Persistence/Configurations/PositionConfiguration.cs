using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmaratHR.Domain.Entities;
using SmaratHR.Domain.Entity;

namespace SmaratHR.Infrastructure.Persistence.Configurations;

public class PositionConfiguration : IEntityTypeConfiguration<Position>
{
    public void Configure(EntityTypeBuilder<Position> builder)
    {
        builder.ToTable("Positions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
               .IsRequired()
               .HasMaxLength(100);

        builder.HasIndex(x => x.Name)
               .IsUnique();

        builder.Property(x => x.Description)
               .HasMaxLength(500);

        builder.Property(x => x.IsActive)
               .HasDefaultValue(true);

        builder.Property(x => x.CreateAt)
               .IsRequired();

        builder.Property(x => x.UpdateAt)
               .IsRequired();

        builder.HasMany(x => x.Employees)
               .WithOne(x => x.Position)
               .HasForeignKey(x => x.PositionId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}