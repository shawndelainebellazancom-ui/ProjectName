namespace ProjectName.Application.DTOs;

public record PersonaDto(
    Guid Id,
    string Role,
    string Expertise,
    string Voice,
    DateTime CreatedAt
);

public record CreatePersonaDto(
    string Role,
    string Expertise,
    string Voice
);


