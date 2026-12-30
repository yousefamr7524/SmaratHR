using FluentValidation;

namespace SmaratHR.Application.Features.Payrolls.Commands.ApprovePayroll;

public class ApprovePayrollCommandValidator
    : AbstractValidator<ApprovePayrollCommand>
{
    public ApprovePayrollCommandValidator()
    {
        RuleFor(x => x.PayrollId)
            .GreaterThan(0);
    }
}