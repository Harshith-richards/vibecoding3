using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Platform.Application.Projects.Commands;
using Platform.Application.Projects.Queries;

namespace Platform.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Authorize(Policy = "Project.Read")]
[Route("api/v{version:apiVersion}/tenants/{tenantId:guid}/projects")]
public sealed class ProjectsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProjectsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<ProjectDto>>> Get(Guid tenantId, CancellationToken ct)
        => Ok(await _mediator.Send(new GetProjectsQuery(tenantId), ct));

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(Guid tenantId, [FromBody] CreateProjectCommand command, CancellationToken ct)
    {
        if (tenantId != command.TenantId) return BadRequest("Tenant mismatch.");
        var id = await _mediator.Send(command, ct);
        return CreatedAtAction(nameof(Get), new { tenantId }, id);
    }
}
