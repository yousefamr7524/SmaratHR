using FluentValidation;

namespace SmaratHR.Application.Features.LeaveBalances.Commands.CarryForwardLeaveBalances;

public class CarryForwardLeaveBalancesCommandValidator
    : AbstractValidator<CarryForwardLeaveBalancesCommand>
{
    public CarryForwardLeaveBalancesCommandValidator()
    {
        RuleFor(x => x.Year)
            .GreaterThan(2024);

        RuleFor(x => x.CarryForwardLimit)
            .GreaterThanOrEqualTo(0);
    }
}