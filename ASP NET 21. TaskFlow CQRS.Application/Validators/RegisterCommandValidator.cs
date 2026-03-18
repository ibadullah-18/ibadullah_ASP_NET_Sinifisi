using FluentValidation;

namespace ASP_NET_21._TaskFlow_CQRS.Application.Features.Auth.Commands;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Request.FirstName)
            .NotEmpty().WithMessage("Username bosh ola bilmez.");
        RuleFor(x => x.Request.LastName)
            .NotEmpty().WithMessage("Username bosh ola bilmez.");

        RuleFor(x => x.Request.Email)
            .NotEmpty().WithMessage("Email bosh ola bilmez.")
            .EmailAddress().WithMessage("Email formati duzgun deyil.");

        RuleFor(x => x.Request.Password)
            .NotEmpty().WithMessage("Password bosh ola bilmez.")
            .MinimumLength(6).WithMessage("Password minimum 6 simvol olmalidir.");
    }
}