using MediatR;
using SmaratHR.API.Services;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.LeaveRequests.Errors;

namespace SmaratHR.Application.Features.LeaveBalances.Queries.GetMyLeaveBalances;

public class GetMyLeaveBalancesQueryHandler
    : IRequestHandler<GetMyLeaveBalancesQuery,
        Result<List<GetMyLeaveBalancesResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public GetMyLeaveBalancesQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<Result<List<GetMyLeaveBalancesResponse>>> Handle(
        GetMyLeaveBalancesQuery request,
        CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is null)
        {
            return Result.Failure<List<GetMyLeaveBalancesResponse>>(
                LeaveRequestErrors.EmployeeNotFound);
        }

        var employee = await _unitOfWork.Employees
            .GetByApplicationUserIdAsync(
                _currentUser.UserId,
                cancellationToken);

        if (employee is null)
        {
            return Result.Failure<List<GetMyLeaveBalancesResponse>>(
                LeaveRequestErrors.EmployeeNotFound);
        }

        var balances = await _unitOfWork.LeaveBalances
            .GetEmployeeBalancesAsync(
                employee.Id,
                cancellationToken);

        var response = balances.Select(x => new GetMyLeaveBalancesResponse
        {
            LeaveTypeId = x.LeaveTypeId,
            LeaveType = x.LeaveType.Name,
            TotalDays = x.TotalDays,
            UsedDays = x.UsedDays,
            RemainingDays = x.RemainingDays,
            IsPaid = x.LeaveType.IsPaid
        }).ToList();

        return Result.Success(response);
    }
}