using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.LeaveBalances.Errors;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Application.Features.LeaveBalances.Commands.AdjustLeaveBalance;

public class AdjustLeaveBalanceCommandHandler
    : IRequestHandler<AdjustLeaveBalanceCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public AdjustLeaveBalanceCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        AdjustLeaveBalanceCommand request,
        CancellationToken cancellationToken)
    {
        var balance = await _unitOfWork.LeaveBalances
            .GetByEmployeeAndTypeAsync(
                request.EmployeeId,
                request.LeaveTypeId,
                cancellationToken);

        if (balance is null)
        {
            return Result.Failure(
                LeaveBalanceErrors.NotFound);
        }

        switch (request.AdjustmentType)
        {
            case LeaveBalanceAdjustmentType.Add:

                balance.TotalDays += request.Days;
                balance.RemainingDays += request.Days;

                break;

            case LeaveBalanceAdjustmentType.Deduct:

                if (balance.RemainingDays < request.Days)
                {
                    return Result.Failure(
                        LeaveBalanceErrors.InsufficientBalance);
                }

                balance.TotalDays -= request.Days;
                balance.RemainingDays -= request.Days;

                break;
        }

        _unitOfWork.LeaveBalances.Update(balance);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}