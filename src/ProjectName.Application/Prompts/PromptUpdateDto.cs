using ProjectName.Application.Mappings;
using ProjectName.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectName.Application.Prompts
{
    public class PromptUpdateDto : ISource<Prompt>
    {
        public string? DisplayName { get; set; }
        public Guid? ContextId { get; set; }
        public Guid? FormatId { get; set; }
        public Guid? ConstraintId { get; set; }
        public Guid? ThoughtId { get; set; }

        /// <summary>
        /// When true, triggers PMCR-O execution after update
        /// Usage: PUT /api/prompts/{id} with body { "triggerExecution": true }
        /// </summary>
        public bool TriggerExecution { get; set; } = false;

        /// <summary>
        /// Execution mode if TriggerExecution is true
        /// </summary>
        public string? ExecutionMode { get; set; } = "auto";

        public Prompt ToDestination()
        {
            // This is used by the mapping logic in BaseController
            return new Prompt
            {
                DisplayName = this.DisplayName,
                ContextId = this.ContextId,
                FormatId = this.FormatId,
                ConstraintId = this.ConstraintId,
                ThoughtId = this.ThoughtId
            };
        }
    }
}
