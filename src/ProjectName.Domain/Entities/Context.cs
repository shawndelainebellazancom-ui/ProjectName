using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectName.Domain.Entities
{
    public class Context : BaseEntity
    {
        public string Background { get; set; } = string.Empty;
        public string Constraints { get; set; } = string.Empty;
        public ICollection<Prompt> Prompts { get; set; } = new List<Prompt>();
    }
}
