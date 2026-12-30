using FluentValidation;

namespace SmaratHR.Application.Features.EmployeeSalaries.Commands.ChangeEmployeeSalary;

public class ChangeEmployeeSalaryCommandValidator
    : AbstractValidator<ChangeEmployeeSalaryCommand>
{
    public ChangeEmployeeSalaryCommandValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0);

        RuleFor(x => x.SalaryStructureId)
            .GreaterThan(0);

        RuleFor(x => x.EffectiveFrom)
            .NotEmpty();
    }
}