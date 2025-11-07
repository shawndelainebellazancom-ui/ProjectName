using ProjectName.Application.Mappings;
using ProjectName.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectName.Application.Prompts
{
    public class PromptReadDto : IDestination<Prompt>
    {
        public Guid Id { get; set; }
        public Guid PersonaId { get; set; }
        public Guid IntentId { get; set; }
        public Guid? ContextId { get; set; }
        public Guid? FormatId { get; set; }
        public Guid? ConstraintId { get; set; }
        public Guid? ThoughtId { get; set; }
        public string? DisplayName { get; set; }
        public string? Version { get; set; }
        public DateTime? LastExecutedAt { get; set; }
        public int ExecutionCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public void FromSource(Prompt source)
        {
            Id = source.Id;
            PersonaId = source.PersonaId;
            IntentId = source.IntentId;
            ContextId = source.ContextId;
            FormatId = source.FormatId;
            ConstraintId = source.ConstraintId;
            ThoughtId = source.ThoughtId;
            DisplayName = source.DisplayName;
            Version = source.Version;
            LastExecutedAt = source.LastExecutedAt;
            ExecutionCount = source.ExecutionCount;
            CreatedAt = source.CreatedAt;
            UpdatedAt = source.UpdatedAt;
        }
    }
}
