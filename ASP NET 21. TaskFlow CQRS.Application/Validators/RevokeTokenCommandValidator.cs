using FluentValidation;

namespace ASP_NET_21._TaskFlow_CQRS.Application.Features.Auth.Commands;

public class RevokeTokenCommandValidator : AbstractValidator<RevokeTokenCommand>
{
    public RevokeTokenCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId bosh ola bilmez.");
    }
}