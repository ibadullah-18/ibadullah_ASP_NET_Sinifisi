using ASP_NET_21._TaskFlow_CQRS.Application.DTOs;
using ASP_NET_21._TaskFlow_CQRS.Application.Services;
using ASP_NET_21._TaskFlow_CQRS.Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ASP_NET_21._TaskFlow_CQRS.Application.Features.Auth.Commands;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResponseDto>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IAuthService _authService;

    public RefreshTokenCommandHandler(
        UserManager<ApplicationUser> userManager,
        IAuthService authService)
    {
        _userManager = userManager;
        _authService = authService;
    }

    public async Task<AuthResponseDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var principal = _authService.GetPrincipalFromExpiredToken(request.Request.AccessToken);
        var email = principal.Identity?.Name;

        if (string.IsNullOrWhiteSpace(email))
            throw new Exception("Access token yanlishdir.");

        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
            throw new Exception("User tapilmadi.");

        if (user.RefreshToken != request.Request.RefreshToken)
            throw new Exception("Refresh token yanlishdir.");

        if (user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            throw new Exception("Refresh token vaxti bitib.");

        var newAccessToken = await _authService.CreateAccessToken(user);
        var newRefreshToken = _authService.GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

        await _userManager.UpdateAsync(user);

        return new AuthResponseDto
        {
            Token = newAccessToken,
            RefreshToken = newRefreshToken
        };
    }
}