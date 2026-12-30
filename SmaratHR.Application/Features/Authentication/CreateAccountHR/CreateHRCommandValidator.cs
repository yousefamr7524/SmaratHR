using FluentValidation;

namespace SmaratHR.Application.Features.Authentication.CreateHR;

public class CreateHRCommandValidator
    : AbstractValidator<CreateHRCommand>
{
    public CreateHRCommandValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8);

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.Password)
            .WithMessage("Passwords do not match.");
    }
}