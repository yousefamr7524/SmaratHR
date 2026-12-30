using FluentValidation;

namespace SmaratHR.Application.Features.EmployeeSalaries.Commands.AssignEmployeeSalary;

public class AssignEmployeeSalaryCommandValidator
    : AbstractValidator<AssignEmployeeSalaryCommand>
{
    public AssignEmployeeSalaryCommandValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0);

        RuleFor(x => x.SalaryStructureId)
            .GreaterThan(0);

        RuleFor(x => x.EffectiveFrom)
            .NotEmpty();
    }
}