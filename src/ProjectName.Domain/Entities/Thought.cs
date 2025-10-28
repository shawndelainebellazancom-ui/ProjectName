using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectName.Domain.Entities
{
    public class Thought : BaseEntity
    {
        public string ReasoningProcess { get; set; } = string.Empty;
        public string Steps { get; set; } = string.Empty;
        public ICollection<Prompt> Prompts { get; set; } = new List<Prompt>();
    }
}
