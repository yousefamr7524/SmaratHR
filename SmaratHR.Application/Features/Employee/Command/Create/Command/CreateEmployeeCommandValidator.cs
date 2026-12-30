using FluentValidation;

namespace SmaratHR.Application.Features.Employee.Command.Create.Command;

public class CreateEmployeeCommandValidator
    : AbstractValidator<CreateEmployeeCommand>
{
    public CreateEmployeeCommandValidator()
    {
        RuleFor(x => x.EmployeeCode)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.MobileNumber)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(x => x.DepartmentId)
            .GreaterThan(0);

        RuleFor(x => x.PositionId)
            .GreaterThan(0);
        RuleFor(x => x.WorkShiftId)
    .GreaterThan(0);
        RuleFor(x => x.Password)
      .NotEmpty()
      .MinimumLength(8);

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.Password)
            .WithMessage("Passwords do not match.");

        RuleFor(x => x.JoiningDate)
            .NotEmpty();
    }
}