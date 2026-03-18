using ASP_NET_21._TaskFlow_CQRS.Application.DTOs;
using ASP_NET_21._TaskFlow_CQRS.Application.Services;
using ASP_NET_21._TaskFlow_CQRS.Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ASP_NET_21._TaskFlow_CQRS.Application.Features.Auth.Commands;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IAuthService _authService;

    public RegisterCommandHandler(
        UserManager<ApplicationUser> userManager,
        IAuthService authService)
    {
        _userManager = userManager;
        _authService = authService;
    }

    public async Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Request.Email);

        if (existingUser is not null)
            throw new Exception("Bu email artiq movcuddur.");

        var user = new ApplicationUser
        {
            UserName = request.Request.UserName,
            Email = request.Request.Email
        };

        var result = await _userManager.CreateAsync(user, request.Request.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(x => x.Description));
            throw new Exception(errors);
        }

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