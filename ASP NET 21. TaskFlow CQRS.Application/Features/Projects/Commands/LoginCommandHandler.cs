using ASP_NET_21._TaskFlow_CQRS.Application.DTOs;
using ASP_NET_21._TaskFlow_CQRS.Application.Services;
using ASP_NET_21._TaskFlow_CQRS.Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ASP_NET_21._TaskFlow_CQRS.Application.Features.Auth.Commands;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IAuthService _authService;

    public LoginCommandHandler(
        UserManager<ApplicationUser> userManager,
        IAuthService authService)
    {
        _userManager = userManager;
        _authService = authService;
    }

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Request.Email);

        if (user is null)
            throw new Exception("Email veya password sehvidir.");

        var passwordValid = await _userManager.CheckPasswordAsync(user, request.Request.Password);

        if (!passwordValid)
            throw new Exception("Email veya password sehvidir.");

        var accessToken = await _authService.CreateAccessToken(user);
        var refreshToken = _authService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

        await _userManager.UpdateAsync(user);

        return new AuthResponseDto
        {
            Token = accessToken,
            RefreshToken = refreshToken
        };
    }
}