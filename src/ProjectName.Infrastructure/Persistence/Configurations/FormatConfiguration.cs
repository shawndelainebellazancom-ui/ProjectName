

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectName.Domain.Entities;

namespace ProjectName.Infrastructure.Persistence.Configurations;

public class FormatConfiguration : IEntityTypeConfiguration<Format>
{
    public void Configure(EntityTypeBuilder<Format> builder)
    {
        builder.ToTable("Formats");
        builder.HasKey(f => f.Id);

        builder.Property(f => f.Schema).IsRequired().HasMaxLength(100);
        builder.Property(f => f.OutputType).HasMaxLength(100);

        builder.Property(f => f.RulesJson).HasColumnType("jsonb");
        builder.Property(f => f.SectionsJson).HasColumnType("jsonb");
        builder.Property(f => f.ObservabilityJson).HasColumnType("jsonb");
        builder.Property(f => f.MetadataJson).HasColumnType("jsonb");

        // Relationships
        builder.HasOne(f => f.Intent)
               .WithMany()
               .HasForeignKey(f => f.IntentId)
               .OnDelete(DeleteBehavior.SetNull);

        // Indexes
        builder.HasIndex(f => f.Schema);
    }
}