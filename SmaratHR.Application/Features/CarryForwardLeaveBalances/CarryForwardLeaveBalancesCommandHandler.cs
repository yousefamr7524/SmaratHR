using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.LeaveBalances.Commands.CarryForwardLeaveBalances;

public class CarryForwardLeaveBalancesCommandHandler
    : IRequestHandler<CarryForwardLeaveBalancesCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public CarryForwardLeaveBalancesCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        CarryForwardLeaveBalancesCommand request,
        CancellationToken cancellationToken)
    {
        var balances = await _unitOfWork.LeaveBalances
     .GetAllWithLeaveTypeAsync(cancellationToken);

        foreach (var balance in balances)
        {
            var carriedDays = Math.Min(
                balance.RemainingDays,
                request.CarryForwardLimit);

            balance.TotalDays =
                balance.LeaveType.DefaultDays + carriedDays;

            balance.UsedDays = 0;

            balance.RemainingDays =
                balance.TotalDays;

            _unitOfWork.LeaveBalances.Update(balance);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}