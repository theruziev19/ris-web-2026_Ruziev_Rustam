using Backend.Models;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
public sealed class SystemController(IAppInfoService infoService) : ControllerBase
{
    [HttpGet("/health")]
    [Produces("text/plain")]
    public ActionResult<string> Health() => Ok("ok");

    [HttpGet("/info")]
    public ActionResult<AppInfo> Info() => Ok(infoService.GetInfo());
}
