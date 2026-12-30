using FluentValidation;

namespace SmaratHR.Application.Features.Employee.Command.Update;

public class UpdateEmployeeCommandValidator
    : AbstractValidator<UpdateEmployeeCommand>
{
    public UpdateEmployeeCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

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
    }
}