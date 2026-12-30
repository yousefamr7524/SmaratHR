using FluentValidation;

namespace SmaratHR.Application.Features.LeaveBalances.Commands.InitializeLeaveBalances;

public class InitializeLeaveBalancesCommandValidator
    : AbstractValidator<InitializeLeaveBalancesCommand>
{
    public InitializeLeaveBalancesCommandValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0);
    }
}