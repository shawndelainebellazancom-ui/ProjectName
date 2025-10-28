using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectName.Domain.Entities
{

    public class Format : BaseEntity
    {
        public string OutputStructure { get; set; } = string.Empty;
        public string Rules { get; set; } = string.Empty;
        public ICollection<Prompt> Prompts { get; set; } = new List<Prompt>();
    }

}
