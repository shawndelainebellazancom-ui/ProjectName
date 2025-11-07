// ProjectName.Application/Mappings/PersonaProfile.cs
using AutoMapper;
using ProjectName.Domain.Entities;
using ProjectName.Application.DTOs.Personas;

namespace ProjectName.Application.Mappings
{
    public class PersonaProfile : Profile
    {
        public PersonaProfile()
        {
            // Entity -> DTO
            CreateMap<Persona, PersonaReadDto>();

            // DTO -> Entity
            CreateMap<PersonaCreateDto, Persona>();
            CreateMap<PersonaUpdateDto, Persona>();
        }
    }
}
