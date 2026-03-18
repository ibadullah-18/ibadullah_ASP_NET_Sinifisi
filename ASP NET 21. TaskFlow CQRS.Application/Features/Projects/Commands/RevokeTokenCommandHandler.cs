using ASP_NET_21._TaskFlow_CQRS.Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ASP_NET_21._TaskFlow_CQRS.Application.Features.Auth.Commands;

public class RevokeTokenCommandHandler : IRequestHandler<RevokeTokenCommand, bool>
{
    private readonly UserManager<ApplicationUser> _userManager;

    public RevokeTokenCommandHandler(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<bool> Handle(RevokeTokenCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.UserId);

        if (user is null)
            throw new Exception("User tapilmadi.");

        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;

        var result = await _userManager.UpdateAsync(user);

        return result.Succeeded;
    }
}