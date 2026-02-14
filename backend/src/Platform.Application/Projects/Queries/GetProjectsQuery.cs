using MediatR;

namespace Platform.Application.Projects.Queries;

public sealed record GetProjectsQuery(Guid TenantId) : IRequest<IReadOnlyCollection<ProjectDto>>;

public sealed record ProjectDto(Guid Id, string Code, string Name, string Status, decimal BudgetAmount, string Currency);
