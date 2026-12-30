using FluentValidation;

namespace SmaratHR.Application.Features.Payrolls.Commands.BulkGeneratePayroll;

public class BulkGeneratePayrollCommandValidator
    : AbstractValidator<BulkGeneratePayrollCommand>
{
    public BulkGeneratePayrollCommandValidator()
    {
        RuleFor(x => x.Year)
            .GreaterThan(2020);

        RuleFor(x => x.Month)
            .InclusiveBetween(1, 12);
    }
}