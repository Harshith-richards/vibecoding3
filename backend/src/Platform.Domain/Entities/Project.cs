using Platform.Domain.Common;
using Platform.Domain.Enums;
using Platform.Domain.ValueObjects;

namespace Platform.Domain.Entities;

public sealed class Project : BaseEntity
{
    public Guid TenantId { get; private set; }
    public string Code { get; private set; }
    public string Name { get; private set; }
    public ProjectStatus Status { get; private set; }
    public decimal BudgetAmount { get; private set; }
    public string Currency { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }

    private Project()
    {
        Code = string.Empty;
        Name = string.Empty;
        Currency = "USD";
    }

    public Project(Guid tenantId, string code, string name, Money budget, DateOnly startDate, DateOnly endDate)
    {
        TenantId = tenantId;
        Code = code;
        Name = name;
        Status = ProjectStatus.Tendering;
        BudgetAmount = budget.Amount;
        Currency = budget.Currency;
        StartDate = startDate;
        EndDate = endDate;
    }

    public void Activate()
    {
        Status = ProjectStatus.Active;
        MarkUpdated();
    }
}
