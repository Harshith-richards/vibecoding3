using MediatR;

namespace Platform.Application.Projects.Commands;

public sealed record CreateProjectCommand(
    Guid TenantId,
    string Code,
    string Name,
    decimal Budget,
    string Currency,
    DateOnly StartDate,
    DateOnly EndDate) : IRequest<Guid>;
