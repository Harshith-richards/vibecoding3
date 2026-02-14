namespace Platform.Application.Abstractions;

public interface ITokenService
{
    string GenerateAccessToken(Guid userId, string email, IEnumerable<string> roles, Guid tenantId);
    string GenerateRefreshToken();
}
