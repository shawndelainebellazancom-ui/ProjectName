using ProjectName.Application.DTOs;
using ProjectName.Domain.Entities;

namespace ProjectName.Application.Mappings;

public static class PromptMappings
{
    public static PromptDto ToDto(this Prompt prompt)
    {
        return new PromptDto(
            prompt.Id,
            prompt.Name,
            prompt.Version,
            prompt.State,
            prompt.PersonaId,
            prompt.IntentId,
            prompt.ContextId,
            prompt.FormatId,
            prompt.ThoughtId,
            prompt.Tags,
            prompt.CreatedAt,
            prompt.UpdatedAt
        );
    }

    public static Prompt ToEntity(this CreatePromptDto dto)
    {
        return new Prompt
        {
            Name = dto.Name,
            Version = dto.Version ?? "1.0.0",
            State = "draft",
            PersonaId = dto.PersonaId,
            IntentId = dto.IntentId,
            ContextId = dto.ContextId,
            FormatId = dto.FormatId,
            ThoughtId = dto.ThoughtId,
            Tags = dto.Tags ?? new List<string>()
        };
    }
}