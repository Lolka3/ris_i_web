namespace backend.Dtos;

public sealed record RetakeRequestResponse(
    int Id,
    int Number,
    string Title,
    int DisciplineId,
    string DisciplineName,
    string Description,
    string Status,
    int? AssigneeUserId,
    DateOnly? RetakeDate,
    TimeOnly? RetakeTime,
    string? Audience,
    DateTimeOffset CreatedAt,
    int CreatedByUserId);
