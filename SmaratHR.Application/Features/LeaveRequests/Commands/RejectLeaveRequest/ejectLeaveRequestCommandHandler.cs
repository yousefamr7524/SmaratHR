using MediatR;
using SmaratHR.API.Services;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.LeaveRequests.Errors;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Application.Features.LeaveRequests.Commands.RejectLeaveRequest;

public class RejectLeaveRequestCommandHandler
    : IRequestHandler<RejectLeaveRequestCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public RejectLeaveRequestCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result> Handle(
        RejectLeaveRequestCommand request,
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

        leaveRequest.Status = LeaveRequestStatus.Rejected;
        leaveRequest.RejectionReason = request.RejectionReason.Trim();
        leaveRequest.ApprovedByEmployeeId = hrEmployee.Id;
        leaveRequest.ApprovedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}