using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HorseEntity = HRM.Assignment.Horse.Domain.Horses.Horse;

namespace HRM.Assignment.Horse.Infrastructure.Persistence.Configurations;

internal sealed class HorseConfiguration : IEntityTypeConfiguration<HorseEntity>
{
    public void Configure(EntityTypeBuilder<HorseEntity> builder)
    {
        builder.ToTable("horses");

        builder.HasKey(h => h.Id);
        builder.Property(h => h.Id).HasColumnName("id").ValueGeneratedNever();

        // Cross-service reference to Identity — no FK (database-per-service).
        builder.Property(h => h.OwnerUserId).HasColumnName("owner_user_id").IsRequired();

        builder.Property(h => h.Name)
            .HasColumnName("name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(h => h.Gender)
            .HasColumnName("gender")
            .HasConversion<short>()
            .IsRequired();

        builder.Property(h => h.DateOfBirth).HasColumnName("date_of_birth");
        builder.Property(h => h.Breed).HasColumnName("breed").HasMaxLength(100);
        builder.Property(h => h.Color).HasColumnName("color").HasMaxLength(50);
        builder.Property(h => h.WeightKg).HasColumnName("weight_kg").HasPrecision(6, 2);
        builder.Property(h => h.HeightCm).HasColumnName("height_cm").HasPrecision(6, 2);

        builder.Property(h => h.Status)
            .HasColumnName("status")
            .HasConversion<short>()
            .IsRequired();

        builder.Property(h => h.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(h => h.CreatedAtUtc).HasColumnName("created_at").IsRequired();
        builder.Property(h => h.UpdatedAtUtc).HasColumnName("updated_at");

        builder.HasIndex(h => h.OwnerUserId).HasDatabaseName("ix_horses_owner_user_id");

        builder.HasMany(h => h.Documents)
            .WithOne()
            .HasForeignKey(d => d.HorseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Metadata
            .FindNavigation(nameof(HorseEntity.Documents))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}
