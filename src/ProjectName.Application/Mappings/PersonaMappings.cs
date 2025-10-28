using ProjectName.Application.DTOs;
using ProjectName.Domain.Entities;

namespace ProjectName.Application.Mappings;

public static class PersonaMappings
{
    public static PersonaDto ToDto(this Persona persona)
    {
        return new PersonaDto(
            persona.Id,
            persona.Role,
            persona.Expertise,
            persona.Voice,
            persona.CreatedAt
        );
    }

    public static Persona ToEntity(this CreatePersonaDto dto)
    {
        return new Persona
        {
            Role = dto.Role,
            Expertise = dto.Expertise,
            Voice = dto.Voice
        };
    }
}