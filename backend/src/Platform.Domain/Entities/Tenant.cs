using Platform.Domain.Common;

namespace Platform.Domain.Entities;

public sealed class Tenant : BaseEntity
{
    public string Name { get; private set; }
    public string RegionCode { get; private set; }
    public ICollection<Project> Projects { get; private set; } = new List<Project>();

    private Tenant() { Name = string.Empty; RegionCode = string.Empty; }

    public Tenant(string name, string regionCode)
    {
        Name = name;
        RegionCode = regionCode;
    }
}
