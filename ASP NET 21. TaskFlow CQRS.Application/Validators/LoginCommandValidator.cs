using FluentValidation;

namespace ASP_NET_21._TaskFlow_CQRS.Application.Features.Auth.Commands;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Request.Email)
            .NotEmpty().WithMessage("Email bosh ola bilmez.");

        RuleFor(x => x.Request.Password)
            .NotEmpty().WithMessage("Password bosh ola bilmez.");
    }
}