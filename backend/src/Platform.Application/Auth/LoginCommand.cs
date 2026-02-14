using MediatR;

namespace Platform.Application.Auth;

public sealed record LoginCommand(string Email, string Password, Guid TenantId) : IRequest<LoginResponse>;

public sealed record LoginResponse(string AccessToken, string RefreshToken, DateTime ExpiresAtUtc);
