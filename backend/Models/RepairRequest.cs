namespace Backend.Models;

public sealed class RepairRequest
{
    public int Id { get; set; }
    public string Number { get; private set; } = null!;
    public required string Title { get; set; }
    public required string Description { get; set; }
    public int SiteId { get; set; }
    public Site Site { get; set; } = null!;
    public string Status { get; set; } = "New";
    public DateTimeOffset CreatedAt { get; set; }
    public int CreatedByUserId { get; set; }
    public int? AssigneeUserId { get; set; }
    public User? Assignee { get; set; }
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? FinishedAt { get; set; }
    public string? CancellationReason { get; set; }
}
