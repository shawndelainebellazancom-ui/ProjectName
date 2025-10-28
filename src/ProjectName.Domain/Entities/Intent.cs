    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectName.Domain.Entities
{
    public class Intent : BaseEntity
    {
        public string Goal { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ICollection<Prompt> Prompts { get; set; } = new List<Prompt>();
    }

}
