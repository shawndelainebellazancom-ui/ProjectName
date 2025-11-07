using ProjectName.Application.Mappings;
using ProjectName.Domain.Entities;

namespace ProjectName.Application.Intents
{
    public class IntentReadDto : IDestination<Intent>
    {
        public Guid Id { get; set; }
        public string Goal { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Scope { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
        public Guid? ParentIntentId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public void FromSource(Intent source)
        {
            Id = source.Id;
            Goal = source.Goal;
            Description = source.Description;
            Scope = source.Scope;
            Level = source.Level;
            ParentIntentId = source.ParentIntentId;
            CreatedAt = source.CreatedAt;
            UpdatedAt = source.UpdatedAt;
        }
    }
}
