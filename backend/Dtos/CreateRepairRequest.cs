using System.Text.Json.Serialization;

namespace Backend.Dtos;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CreateRepairRequest(string Title, int SiteId, string Description);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record AssignEngineer(int AssigneeUserId);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ChangeStatus(string Status, string? CancellationReason = null);
