using HRM.Assignment.Identity.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Assignment.Identity.Infrastructure.Persistence.Configurations;

internal sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("refresh_tokens");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnName("id").ValueGeneratedNever();

        builder.Property(t => t.UserId).HasColumnName("user_id").IsRequired();

        builder.Property(t => t.Token)
            .HasColumnName("token")
            .HasMaxLength(512)
            .IsRequired();

        builder.Property(t => t.ExpiresAtUtc).HasColumnName("expires_at").IsRequired();
        builder.Property(t => t.RevokedAtUtc).HasColumnName("revoked_at");
        builder.Property(t => t.CreatedAtUtc).HasColumnName("created_at").IsRequired();

        builder.HasIndex(t => t.Token).HasDatabaseName("ix_refresh_tokens_token");
    }
}
