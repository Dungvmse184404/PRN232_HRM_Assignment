using HRM.Assignment.Horse.Domain.Horses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Assignment.Horse.Infrastructure.Persistence.Configurations;

internal sealed class HorseDocumentConfiguration : IEntityTypeConfiguration<HorseDocument>
{
    public void Configure(EntityTypeBuilder<HorseDocument> builder)
    {
        builder.ToTable("horse_documents");

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).HasColumnName("id").ValueGeneratedNever();

        builder.Property(d => d.HorseId).HasColumnName("horse_id").IsRequired();

        builder.Property(d => d.DocType)
            .HasColumnName("doc_type")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(d => d.FileUrl)
            .HasColumnName("file_url")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(d => d.UploadedAtUtc).HasColumnName("uploaded_at").IsRequired();
    }
}
