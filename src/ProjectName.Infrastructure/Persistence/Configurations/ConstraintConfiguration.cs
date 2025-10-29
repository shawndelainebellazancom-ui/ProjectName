using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectName.Domain.Entities;
using ProjectName.Infrastructure.Persistence;

namespace ProjectName.Infrastructure.Persistence.Configurations
{
    public class ConstraintConfiguration : EntityBaseConfiguration<Constraint>
    {
        public override void Configure(EntityTypeBuilder<Constraint> builder)
        {
            base.Configure(builder);

            builder.ToTable("Constraints");

            // Properties
            builder.Property(c => c.Name)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(c => c.Boundaries)
                   .HasConversion(
                       v => string.Join(";", v),
                       v => v.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList()
                   )
                   .Metadata.SetValueComparer(ValueComparers.StringList);

            builder.Property(c => c.Requirements)
                   .HasConversion(
                       v => string.Join(";", v),
                       v => v.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList()
                   )
                   .Metadata.SetValueComparer(ValueComparers.StringList);

            builder.HasOne<Persona>()
                   .WithMany()
                   .HasForeignKey(c => c.PersonaId);

            builder.HasOne<Intent>()
                   .WithMany()
                   .HasForeignKey(c => c.IntentId);
        }
    }
}
