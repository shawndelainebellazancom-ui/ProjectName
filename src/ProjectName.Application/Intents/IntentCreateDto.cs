using ProjectName.Application.Mappings;
using ProjectName.Domain.Entities;

namespace ProjectName.Application.Intents
{
    public class IntentCreateDto : ISource<Intent>
    {
        public string Goal { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Scope { get; set; } = "";
        public string Level { get; set; } = "Base";
        public Guid? ParentIntentId { get; set; }

        public Intent ToDestination()
        {
            return new Intent
            {
                Id = Guid.NewGuid(),
                Goal = this.Goal,
                Description = this.Description,
                Scope = this.Scope,
                Level = this.Level,
                ParentIntentId = this.ParentIntentId,
                Tags = new System.Collections.Generic.List<string>(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsActive = true,
                IsDeleted = false
            };
        }
    }
}
