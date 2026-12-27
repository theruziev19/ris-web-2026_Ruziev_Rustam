namespace Backend.Models;

public sealed record RepairRequest(
    int Id, string Number, string Title, int SiteId, string Description,
    int CreatedByUserId, DateTimeOffset CreatedAt,
    string Status = "New", int? AssigneeUserId = null,
    DateTimeOffset? StartedAt = null, DateTimeOffset? FinishedAt = null,
    string? CancellationReason = null);
