namespace Backend.Models;

public sealed class User
{
    public string? Login { get; set; }
    public string? PasswordHash { get; set; }
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Role { get; set; }
}
