using ProjectName.Application.Mappings;
using ProjectName.Domain.Entities;

namespace ProjectName.Application.Intents
{
    public class IntentUpdateDto : ISource<Intent>
    {
        public string? Goal { get; set; }
        public string? Description { get; set; }
        public string? Scope { get; set; }
        public string? Level { get; set; }
        public Guid? ParentIntentId { get; set; }

        public Intent ToDestination()
        {
            return new Intent
            {
                Goal = this.Goal ?? string.Empty,
                Description = this.Description,
                Scope = this.Scope ?? string.Empty,
                Level = this.Level ?? "Base",
                ParentIntentId = this.ParentIntentId
            };
        }
    }
}
