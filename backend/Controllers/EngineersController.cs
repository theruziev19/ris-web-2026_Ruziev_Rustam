using Backend.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

public sealed record EngineerOption(int Id, string Name);

[ApiController]
[Authorize(Roles = "Dispatcher")]
[Route("api/engineers")]
public sealed class EngineersController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public Task<EngineerOption[]> List(CancellationToken cancellationToken) =>
        db.Users.AsNoTracking()
            .Where(user => user.Role == "Engineer" && user.Login != null && user.PasswordHash != null)
            .OrderBy(user => user.Name)
            .Select(user => new EngineerOption(user.Id, user.Name))
            .ToArrayAsync(cancellationToken);
}
