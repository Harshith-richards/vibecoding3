using MediatR;
using Platform.Application.Abstractions;

namespace Platform.Application.Auth;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IAuthService _authService;
    private readonly ITokenService _tokenService;

    public LoginCommandHandler(IAuthService authService, ITokenService tokenService)
    {
        _authService = authService;
        _tokenService = tokenService;
    }

    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var principal = await _authService.ValidateUserAsync(request.Email, request.Password, cancellationToken);
        var access = _tokenService.GenerateAccessToken(principal.UserId, principal.Email, principal.Roles, request.TenantId);
        var refresh = _tokenService.GenerateRefreshToken();
        return new LoginResponse(access, refresh, DateTime.UtcNow.AddMinutes(30));
    }
}
