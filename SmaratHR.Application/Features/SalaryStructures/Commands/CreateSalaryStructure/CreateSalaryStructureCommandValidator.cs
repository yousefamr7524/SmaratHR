using FluentValidation;

namespace SmaratHR.Application.Features.SalaryStructures.Commands.CreateSalaryStructure;

public class CreateSalaryStructureCommandValidator
    : AbstractValidator<CreateSalaryStructureCommand>
{
    public CreateSalaryStructureCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.BasicSalary)
            .GreaterThan(0);

        RuleFor(x => x.HousingAllowance)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.TransportationAllowance)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.OtherAllowance)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.InsuranceDeduction)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.TaxDeduction)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.OvertimeRatePerMinute)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.LateDeductionPerMinute)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.LeaveDeductionPerDay)
            .GreaterThanOrEqualTo(0);
    }
}