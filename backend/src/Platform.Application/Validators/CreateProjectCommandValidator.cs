using FluentValidation;
using Platform.Application.Projects.Commands;

namespace Platform.Application.Validators;

public sealed class CreateProjectCommandValidator : AbstractValidator<CreateProjectCommand>
{
    public CreateProjectCommandValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().MaximumLength(32);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(256);
        RuleFor(x => x.Budget).GreaterThan(0);
        RuleFor(x => x.Currency).Length(3);
        RuleFor(x => x.EndDate).GreaterThan(x => x.StartDate);
    }
}
