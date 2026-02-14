using Microsoft.AspNetCore.Identity;
using Platform.Application.Abstractions;
using Platform.Infrastructure.Data;

namespace Platform.Infrastructure.Auth;

public sealed class IdentityAuthService : IAuthService
{
    private readonly UserManager<AppUser> _userManager;

    public IdentityAuthService(UserManager<AppUser> userManager) => _userManager = userManager;

    public async Task<(Guid UserId, string Email, IReadOnlyCollection<string> Roles)> ValidateUserAsync(string email, string password, CancellationToken ct)
    {
        var user = await _userManager.FindByEmailAsync(email) ?? throw new UnauthorizedAccessException("Invalid credentials.");
        if (!await _userManager.CheckPasswordAsync(user, password))
            throw new UnauthorizedAccessException("Invalid credentials.");

        var roles = await _userManager.GetRolesAsync(user);
        return (user.Id, user.Email!, roles.ToArray());
    }
}
