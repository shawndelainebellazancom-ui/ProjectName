using ProjectName.Application.Mappings;
using ProjectName.Domain.Entities;

namespace ProjectName.Application.DTOs.Personas
{
    public class PersonaReadDto : IDestination<Persona>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        public void FromSource(Persona source)
        {
            Id = source.Id;
            Name = source.Name;
            Role = source.Role;
        }
    }

}