using FluentValidation;

namespace SmaratHR.Application.Features.Payrolls.Commands.DeletePayroll;

public class DeletePayrollCommandValidator
    : AbstractValidator<DeletePayrollCommand>
{
    public DeletePayrollCommandValidator()
    {
        RuleFor(x => x.PayrollId)
            .GreaterThan(0);
    }
}