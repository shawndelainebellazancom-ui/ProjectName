using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectName.Domain.Entities;
using ProjectName.Infrastructure.Persistence;
using ProjectName.Infrastructure.Persistence.Configurations;

namespace YourProject.Persistence.Configurations
{
    public class ThoughtConfiguration : EntityBaseConfiguration<Thought>
    {
        public override void Configure(EntityTypeBuilder<Thought> builder)
        {
            base.Configure(builder);

            builder.ToTable("Thoughts");

            builder.Property(t => t.Model).IsRequired();
            builder.Property(t => t.Outcome).HasMaxLength(2000);

            // Steps stored as delimited string
            builder.Property(t => t.Steps)
                   .HasConversion(
                       v => string.Join(";", v),
                       v => v.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList()
                   )
                   .Metadata.SetValueComparer(ValueComparers.StringList);


            builder.HasOne<Persona>()
                   .WithMany()
                   .HasForeignKey(t => t.PersonaId);

            builder.HasOne<Intent>()
                   .WithMany()
                   .HasForeignKey(t => t.IntentId);
        }
    }
}
