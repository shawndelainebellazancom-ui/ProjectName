using ProjectName.Application.DTOs;
using ProjectName.Domain.Entities;

namespace ProjectName.Application.Mappings;

public static class IntentMappings
{
    public static IntentDto ToDto(this Intent intent)
    {
        return new IntentDto(
            intent.Id,
            intent.Goal,
            intent.Description,
            intent.CreatedAt
        );
    }

    public static Intent ToEntity(this CreateIntentDto dto)
    {
        return new Intent
        {
            Goal = dto.Goal,
            Description = dto.Description
        };
    }
}