using FluentValidation;

namespace SmaratHR.Application.Features.LeaveBalances.Commands.AdjustLeaveBalance;

public class AdjustLeaveBalanceCommandValidator
    : AbstractValidator<AdjustLeaveBalanceCommand>
{
    public AdjustLeaveBalanceCommandValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0);

        RuleFor(x => x.LeaveTypeId)
            .GreaterThan(0);

        RuleFor(x => x.Days)
            .GreaterThan(0);
    }
}