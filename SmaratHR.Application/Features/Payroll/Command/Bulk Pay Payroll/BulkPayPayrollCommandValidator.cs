using FluentValidation;

namespace SmaratHR.Application.Features.Payrolls.Commands.BulkPayPayroll;

public class BulkPayPayrollCommandValidator
    : AbstractValidator<BulkPayPayrollCommand>
{
    public BulkPayPayrollCommandValidator()
    {
        RuleFor(x => x.Year)
            .GreaterThan(2020);

        RuleFor(x => x.Month)
            .InclusiveBetween(1, 12);
    }
}