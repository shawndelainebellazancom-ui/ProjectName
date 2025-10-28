using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectName.Domain.Entities
{

    public class Constraint : BaseEntity
    {
        public string Boundary { get; set; } = string.Empty;
        public string Requirements { get; set; } = string.Empty;
        public Guid PromptId { get; set; }
        public Prompt? Prompt { get; set; }
    }
}
