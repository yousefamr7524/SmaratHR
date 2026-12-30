using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.LeaveBalances.Queries.GetEmployeeLeaveBalances;

public class GetEmployeeLeaveBalancesQueryHandler
    : IRequestHandler<
        GetEmployeeLeaveBalancesQuery,
        Result<List<EmployeeLeaveBalanceResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetEmployeeLeaveBalancesQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<EmployeeLeaveBalanceResponse>>> Handle(
        GetEmployeeLeaveBalancesQuery request,
        CancellationToken cancellationToken)
    {
        var balances = await _unitOfWork.LeaveBalances
            .GetEmployeeBalancesAsync(
                request.EmployeeId,
                cancellationToken);

        var response = balances
            .Select(x => new EmployeeLeaveBalanceResponse
            {
                LeaveTypeId = x.LeaveTypeId,
                LeaveType = x.LeaveType.Name,
                TotalDays = x.TotalDays,
                UsedDays = x.UsedDays,
                RemainingDays = x.RemainingDays
            })
            .ToList();

        return Result.Success(response);
    }
}