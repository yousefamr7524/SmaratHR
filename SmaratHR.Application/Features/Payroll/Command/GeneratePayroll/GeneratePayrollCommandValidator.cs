using FluentValidation;

namespace SmaratHR.Application.Features.Payroll.Command.GeneratePayroll;

public class GeneratePayrollCommandValidator
    : AbstractValidator<GeneratePayrollCommand>
{
    public GeneratePayrollCommandValidator()
    {
        RuleFor(x => x.Month)
            .InclusiveBetween(1, 12);

        RuleFor(x => x.Year)
            .GreaterThan(2020);
    }
}