using Microsoft.AspNetCore.Identity;

namespace Platform.Infrastructure.Data;

public sealed class AppUser : IdentityUser<Guid>
{
    public string DisplayName { get; set; } = string.Empty;
}
