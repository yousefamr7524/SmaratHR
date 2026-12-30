using FluentValidation;

namespace SmaratHR.Application.Features.Payrolls.Commands.BulkApprovePayroll;

public class BulkApprovePayrollCommandValidator
    : AbstractValidator<BulkApprovePayrollCommand>
{
    public BulkApprovePayrollCommandValidator()
    {
        RuleFor(x => x.Year)
            .GreaterThan(2020);

        RuleFor(x => x.Month)
            .InclusiveBetween(1, 12);
    }
}