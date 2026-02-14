using MediatR;
using Microsoft.EntityFrameworkCore;
using Platform.Application.Abstractions;

namespace Platform.Application.Projects.Queries;

public sealed class GetProjectsQueryHandler : IRequestHandler<GetProjectsQuery, IReadOnlyCollection<ProjectDto>>
{
    private readonly IApplicationDbContext _db;

    public GetProjectsQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<IReadOnlyCollection<ProjectDto>> Handle(GetProjectsQuery request, CancellationToken cancellationToken)
    {
        return await _db.Projects
            .AsNoTracking()
            .Where(p => p.TenantId == request.TenantId)
            .Select(p => new ProjectDto(p.Id, p.Code, p.Name, p.Status.ToString(), p.BudgetAmount, p.Currency))
            .ToListAsync(cancellationToken);
    }
}
