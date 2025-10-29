using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectName.Domain.Entities;
using ProjectName.Infrastructure.Persistence;
using ProjectName.Infrastructure.Persistence.Configurations;

public class FormatConfiguration : EntityBaseConfiguration<Format>
{
    public override void Configure(EntityTypeBuilder<Format> builder)
    {
        base.Configure(builder);


        builder.ToTable("Formats");

        builder.Property(f => f.Schema).IsRequired().HasMaxLength(200);

        builder.Property(f => f.Observability)
               .HasConversion(
                   v => string.Join(";", v),
                   v => v.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList()
               )
               .Metadata.SetValueComparer(ValueComparers.StringList);

        builder.Property(f => f.Rules)
               .HasConversion(
                   v => string.Join(";", v),
                   v => v.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList()
               )
               .Metadata.SetValueComparer(ValueComparers.StringList);


        builder.HasOne<Intent>()
               .WithMany()
               .HasForeignKey(f => f.IntentId);
    }
}
