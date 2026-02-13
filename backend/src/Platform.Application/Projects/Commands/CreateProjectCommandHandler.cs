using MediatR;
using Platform.Application.Abstractions;
using Platform.Domain.Entities;
using Platform.Domain.ValueObjects;

namespace Platform.Application.Projects.Commands;

public sealed class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, Guid>
{
    private readonly IApplicationDbContext _db;

    public CreateProjectCommandHandler(IApplicationDbContext db) => _db = db;

    public async Task<Guid> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = new Project(
            request.TenantId,
            request.Code,
            request.Name,
            Money.Create(request.Budget, request.Currency),
            request.StartDate,
            request.EndDate);

        _db.Projects.Add(project);
        await _db.SaveChangesAsync(cancellationToken);
        return project.Id;
    }
}
