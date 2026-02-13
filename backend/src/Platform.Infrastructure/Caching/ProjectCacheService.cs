using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using Platform.Application.Projects.Queries;

namespace Platform.Infrastructure.Caching;

public sealed class ProjectCacheService
{
    private readonly IDistributedCache _cache;

    public ProjectCacheService(IDistributedCache cache) => _cache = cache;

    public async Task CacheProjectsAsync(Guid tenantId, IReadOnlyCollection<ProjectDto> projects, CancellationToken ct)
    {
        var key = $"tenant:{tenantId}:projects";
        var payload = JsonSerializer.Serialize(projects);
        await _cache.SetStringAsync(key, payload, new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5) }, ct);
    }
}
