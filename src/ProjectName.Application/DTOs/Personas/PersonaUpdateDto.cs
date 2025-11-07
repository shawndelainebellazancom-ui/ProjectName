using ProjectName.Application.Mappings;
using ProjectName.Domain.Entities;

namespace ProjectName.Application.DTOs.Personas
{
    public class PersonaUpdateDto : ISource<Persona>
    {
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        public Persona ToDestination()
        {
            return new Persona
            {
                Name = this.Name,
                Role = this.Role
            };
        }
    }
}