using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectName.Domain.Entities;
using ProjectName.Infrastructure.Persistence.Configurations;

public class PluginConfiguration : EntityBaseConfiguration<Plugin>
{
    public override void Configure(EntityTypeBuilder<Plugin> builder)
    {
        base.Configure(builder);


        builder.ToTable("Plugins");

        builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Description).HasMaxLength(1000);
        builder.Property(p => p.OpenApiUrl).IsRequired().HasMaxLength(500);
        builder.Property(p => p.Version).IsRequired().HasMaxLength(50);

        builder.Property(p => p.IsActive).IsRequired();
        builder.Property(p => p.IsManifestation).IsRequired();

        builder.Property(p => p.RegisteredAt).IsRequired();

        builder.HasOne<Plugin>()
               .WithMany()
               .HasForeignKey(p => p.ManifestationSourceId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
