using Microsoft.AspNetCore.Authorization;
using Backend.Dtos;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[Authorize(Roles = "Dispatcher,Engineer,ChiefEngineer")]
[ApiController]
[Route("api/repair-requests")]
[ProducesResponseType<ProblemDetails>(500)]
public sealed class RepairRequestsController(RepairRequestService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<RepairRequestResponse[]>(200)]
    public Task<RepairRequestResponse[]> List() => service.List();

    [HttpGet("{id:int}")]
    [ProducesResponseType<RepairRequestResponse>(200)]
    [ProducesResponseType<ProblemDetails>(404)]
    public Task<RepairRequestResponse> Get(int id) => service.Get(id);

    [Authorize(Roles = "Dispatcher")]
    [HttpPost]
    [ProducesResponseType<RepairRequestResponse>(201)]
    [ProducesResponseType<ProblemDetails>(400)]
    public async Task<ActionResult<RepairRequestResponse>> Create(CreateRepairRequest body)
    {
        HttpContext.Items["siteId"] = body.SiteId;
        var item = await service.Create(body);
        return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
    }

    [Authorize(Roles = "Dispatcher")]
    [HttpPatch("{id:int}/assignee")]
    [ProducesResponseType<RepairRequestResponse>(200)]
    [ProducesResponseType<ProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(404)]
    [ProducesResponseType<ProblemDetails>(409)]
    public Task<RepairRequestResponse> Assign(int id, AssignEngineer body)
        => service.Assign(id, body.AssigneeUserId);

    [Authorize(Roles = "Engineer")]
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType<RepairRequestResponse>(200)]
    [ProducesResponseType<ProblemDetails>(400)]
    [ProducesResponseType<ProblemDetails>(404)]
    [ProducesResponseType<ProblemDetails>(409)]
    public Task<RepairRequestResponse> Change(int id, ChangeStatus body) => service.Change(id, body);
}
