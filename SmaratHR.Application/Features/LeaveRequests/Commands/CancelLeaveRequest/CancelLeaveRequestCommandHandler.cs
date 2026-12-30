using MediatR;
using SmaratHR.API.Services;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.LeaveRequests.Errors;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Application.Features.LeaveRequests.Commands.CancelLeaveRequest;

public class CancelLeaveRequestCommandHandler
    : IRequestHandler<CancelLeaveRequestCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public CancelLeaveRequestCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(
        CancelLeaveRequestCommand request,
        CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is null)
        {
            return Result.Failure(
                LeaveRequestErrors.EmployeeNotFound);
        }

        var employee = await _unitOfWork.Employees
            .GetByApplicationUserIdAsync(
                _currentUser.UserId,
                cancellationToken);

        if (employee is null)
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

        if (leaveRequest.EmployeeId != employee.Id)
        {
            return Result.Failure(
                LeaveRequestErrors.Unauthorized);
        }

        if (leaveRequest.Status != LeaveRequestStatus.Pending)
        {
            return Result.Failure(
                LeaveRequestErrors.InvalidStatus);
        }

        leaveRequest.Status = LeaveRequestStatus.Cancelled;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}