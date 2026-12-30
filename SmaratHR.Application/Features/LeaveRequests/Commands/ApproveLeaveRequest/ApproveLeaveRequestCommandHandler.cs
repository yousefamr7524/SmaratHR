using MediatR;
using SmaratHR.API.Services;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.LeaveRequests.Errors;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Application.Features.LeaveRequests.Commands.ApproveLeaveRequest;

public class ApproveLeaveRequestCommandHandler
    : IRequestHandler<ApproveLeaveRequestCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public ApproveLeaveRequestCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result> Handle(
        ApproveLeaveRequestCommand request,
        CancellationToken cancellationToken)
    {
        if (_currentUserService.UserId is null)
        {
            return Result.Failure(
                LeaveRequestErrors.EmployeeNotFound);
        }

        var hrEmployee = await _unitOfWork.Employees
            .GetByApplicationUserIdAsync(
                _currentUserService.UserId,
                cancellationToken);

        if (hrEmployee is null)
        {
            return Result.Failure(
                LeaveRequestErrors.EmployeeNotFound);
        }

        var leaveRequest = await _unitOfWork.LeaveRequests
            .GetWithDetailsAsync(
                request.LeaveRequestId,
                cancellationToken);

        if (leaveRequest is null)
        {
            return Result.Failure(
                LeaveRequestErrors.NotFound);
        }

        if (leaveRequest.Status != LeaveRequestStatus.Pending)
        {
            return Result.Failure(
                LeaveRequestErrors.InvalidStatus);
        }

        var leaveBalance = await _unitOfWork.LeaveBalances
            .GetByEmployeeAndTypeAsync(
                leaveRequest.EmployeeId,
                leaveRequest.LeaveTypeId,
                cancellationToken);

        if (leaveBalance is null)
        {
            return Result.Failure(
                LeaveRequestErrors.InsufficientBalance);
        }

        if (leaveBalance.RemainingDays < leaveRequest.ChargeableDays)
        {
            return Result.Failure(
                LeaveRequestErrors.InsufficientBalance);
        }

        leaveBalance.UsedDays += leaveRequest.ChargeableDays;
        leaveBalance.RemainingDays -= leaveRequest.ChargeableDays;

        leaveRequest.Status = LeaveRequestStatus.Approved;
        leaveRequest.ApprovedAt = DateTime.UtcNow;
        leaveRequest.ApprovedByEmployeeId = hrEmployee.Id;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}