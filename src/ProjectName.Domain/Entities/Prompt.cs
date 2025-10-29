using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectName.Domain.Entities
{
    public class Prompt : EntityBase
    {
        public Guid PersonaId { get; set; }
        public required Persona Persona { get; set; }

        public Guid IntentId { get; set; }
        public required Intent Intent { get; set; }

        public Guid? ContextId { get; set; }
        public Context? Context { get; set; }

        public Guid? FormatId { get; set; }
        public Format? Format { get; set; }

        public Guid? ConstraintId { get; set; }
        public Constraint? Constraints { get; set; }

        public Guid? ThoughtId { get; set; }
        public Thought? Thought { get; set; }
    }
}
