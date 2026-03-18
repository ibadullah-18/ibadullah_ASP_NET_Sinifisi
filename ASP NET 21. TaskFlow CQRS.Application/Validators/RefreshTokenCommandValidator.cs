using FluentValidation;

namespace ASP_NET_21._TaskFlow_CQRS.Application.Features.Auth.Commands;

public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {

        RuleFor(x => x.Request.RefreshToken)
            .NotEmpty().WithMessage("Refresh token bosh ola bilmez.");
    }
}