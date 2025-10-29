using System;
using System.Collections.Generic;

namespace ProjectName.Domain.Entities
{
    public class Thought : EntityBase
    {
        public required string Model { get; set; } // ChainOfThought, TreeOfThought, GraphOfThought
        public List<string> Steps { get; set; } = new();
        public Guid? PersonaId { get; set; }
        public Guid? IntentId { get; set; }
        public string? Outcome { get; set; }
    }
}
