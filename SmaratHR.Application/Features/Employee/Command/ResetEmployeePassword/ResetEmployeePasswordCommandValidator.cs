using FluentValidation;

namespace SmaratHR.Application.Features.EmployeeAccounts.Commands.ResetEmployeePassword;

public class ResetEmployeePasswordCommandValidator
    : AbstractValidator<ResetEmployeePasswordCommand>
{
    public ResetEmployeePasswordCommandValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0);

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .MinimumLength(8);

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.NewPassword)
            .WithMessage("Passwords do not match.");
    }
}