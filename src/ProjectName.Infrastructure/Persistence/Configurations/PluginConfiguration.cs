using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectName.Domain.Entities;
using ProjectName.Infrastructure.Persistence.Configurations;

namespace ProjectName.Infrastructure.Persistence.Configurations;

public class PluginConfiguration : IEntityTypeConfiguration<Plugin>
{
    public void Configure(EntityTypeBuilder<Plugin> builder)
    {
        builder.ToTable("Plugins");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Description).HasMaxLength(1000);
        builder.Property(p => p.OpenApiUrl).IsRequired().HasMaxLength(500);
        builder.Property(p => p.Version).IsRequired().HasMaxLength(50);

        builder.Property(p => p.TagsJson).HasColumnType("jsonb");
        builder.Property(p => p.CapabilitiesJson).HasColumnType("jsonb");
        builder.Property(p => p.MetadataJson).HasColumnType("jsonb");

        // Self-referencing relationship for manifestations
        builder.HasOne(p => p.ManifestationSource)
               .WithMany(p => p.Manifestations)
               .HasForeignKey(p => p.ManifestationSourceId)
               .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(p => p.Name);
        builder.HasIndex(p => p.IsManifestation);
        builder.HasIndex(p => p.IsEnabled);
        builder.HasIndex(p => p.RegisteredAt);
    }
}