using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectName.Domain.Entities
{

    public class Prompt : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Version { get; set; } = "1.0.0";
        public string State { get; set; } = "draft"; // draft, active, archived

        // PMCR-O Cognitive Directives
        public Guid? PersonaId { get; set; }
        public Persona? Persona { get; set; }

        public Guid? IntentId { get; set; }
        public Intent? Intent { get; set; }

        public Guid? ContextId { get; set; }
        public Context? Context { get; set; }

        public Guid? FormatId { get; set; }
        public Format? Format { get; set; }

        public Guid? ThoughtId { get; set; }
        public Thought? Thought { get; set; }

        public ICollection<Constraint> Constraints { get; set; } = new List<Constraint>();
        public List<string> Tags { get; set; } = new();
    }
}
