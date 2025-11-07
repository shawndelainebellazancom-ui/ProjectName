using ProjectName.Application.Mappings;
using ProjectName.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectName.Application.Prompts
{
    public class PromptCreateDto : ISource<Prompt>
    {
        public Guid PersonaId { get; set; }
        public Guid IntentId { get; set; }
        public Guid? ContextId { get; set; }
        public Guid? FormatId { get; set; }
        public Guid? ConstraintId { get; set; }
        public Guid? ThoughtId { get; set; }
        public string? DisplayName { get; set; }

        public Prompt ToDestination()
        {
            // Note: Prompt requires Persona and Intent navigation properties
            // These will be loaded by EF Core based on the IDs
            return new Prompt
            {
                PersonaId = this.PersonaId,
                IntentId = this.IntentId,
                ContextId = this.ContextId,
                FormatId = this.FormatId,
                ConstraintId = this.ConstraintId,
                ThoughtId = this.ThoughtId,
                DisplayName = this.DisplayName,
                Version = "1.0.0",
                ExecutionCount = 0
            };
        }
    }
}
