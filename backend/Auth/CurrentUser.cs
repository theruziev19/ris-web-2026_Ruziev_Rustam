using System.Security.Claims;

namespace Backend.Auth;

public sealed class CurrentUser(IHttpContextAccessor accessor)
{
    private ClaimsPrincipal Principal => accessor.HttpContext!.User;
    public int Id => int.Parse(Principal.FindFirstValue(ClaimTypes.NameIdentifier)!);
    public bool IsEngineer => Principal.IsInRole("Engineer");
}
