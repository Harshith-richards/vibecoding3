namespace Platform.Application.Abstractions;

public interface IAuthService
{
    Task<(Guid UserId, string Email, IReadOnlyCollection<string> Roles)> ValidateUserAsync(string email, string password, CancellationToken ct);
}
