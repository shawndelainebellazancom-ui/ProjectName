using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectName.Domain.Entities
{

    public class Persona : BaseEntity
    {
        public string Role { get; set; } = string.Empty;
        public string Expertise { get; set; } = string.Empty;
        public string Voice { get; set; } = string.Empty;
        public ICollection<Prompt> Prompts { get; set; } = new List<Prompt>();
    }
}
