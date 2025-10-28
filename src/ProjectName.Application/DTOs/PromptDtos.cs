namespace ProjectName.Application.DTOs;

public record PromptDto(
    Guid Id,
    string Name,
    string Version,
    string State,
    Guid? PersonaId,
    Guid? IntentId,
    Guid? ContextId,
    Guid? FormatId,
    Guid? ThoughtId,
    List<string> Tags,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record CreatePromptDto(
    string Name,
    string? Version,
    Guid? PersonaId,
    Guid? IntentId,
    Guid? ContextId,
    Guid? FormatId,
    Guid? ThoughtId,
    List<string>? Tags
);

public record UpdatePromptDto(
    string Name,
    string Version,
    string State
);