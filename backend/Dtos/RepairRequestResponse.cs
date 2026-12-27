namespace Backend.Dtos;

public sealed record RepairRequestResponse(
    int Id, string Number, string Title, int SiteId, string SiteName, string Description,
    int CreatedByUserId, DateTimeOffset CreatedAt, string Status,
    int? AssigneeUserId, string? AssigneeName, DateTimeOffset? StartedAt,
    DateTimeOffset? FinishedAt, string? CancellationReason);
