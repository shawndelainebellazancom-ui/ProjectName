namespace ProjectName.Application.DTOs;

public record IntentDto(
    Guid Id,
    string Goal,
    string Description,
    DateTime CreatedAt
);

public record CreateIntentDto(
    string Goal,
    string Description
);