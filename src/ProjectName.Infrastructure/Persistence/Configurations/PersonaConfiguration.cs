using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectName.Domain.Entities;
using YourProject.Persistence.Configurations;

namespace ProjectName.Infrastructure.Persistence.Configurations;
public class PersonaConfiguration : EntityBaseConfiguration<Persona>
{
    public override void Configure(EntityTypeBuilder<Persona> builder)
    {
        base.Configure(builder);

        builder.ToTable("Personas");

        builder.Property(p => p.Role).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Voice).IsRequired().HasMaxLength(200);

        builder.Property(p => p.MetaLevel).IsRequired();
        builder.Property(p => p.Expertise)
               .HasConversion(
                   v => string.Join(";", v),
                   v => v.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList()
               )
               .Metadata.SetValueComparer(ValueComparers.StringList);

        builder.Property(p => p.StageAffinity)
               .HasConversion(
                   v => string.Join(";", v),
                   v => v.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList()
               )
               .Metadata.SetValueComparer(ValueComparers.StringList);

    }
}