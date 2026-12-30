using MediatR;
using SmaratHR.API.Services;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.LeaveRequests.Errors;

namespace SmaratHR.Application.Features.LeaveRequests.Queries.GetMyLeaveRequests;

public class GetMyLeaveRequestsQueryHandler
    : IRequestHandler<GetMyLeaveRequestsQuery,
        Result<List<GetMyLeaveRequestsResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public GetMyLeaveRequestsQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<Result<List<GetMyLeaveRequestsResponse>>> Handle(
        GetMyLeaveRequestsQuery request,
        CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is null)
            return Result.Failure<List<GetMyLeaveRequestsResponse>>(
                LeaveRequestErrors.EmployeeNotFound);

        var employee = await _unitOfWork.Employees
            .GetByApplicationUserIdAsync(
                _currentUser.UserId,
                cancellationToken);

        if (employee is null)
            return Result.Failure<List<GetMyLeaveRequestsResponse>>(
                LeaveRequestErrors.EmployeeNotFound);

        var requests = await _unitOfWork.LeaveRequests
            .GetEmployeeRequestsAsync(
                employee.Id,
                cancellationToken);

        var response = requests.Select(x => new GetMyLeaveRequestsResponse
        {
            Id = x.Id,
            LeaveType = x.LeaveType.Name,
            StartDate = x.StartDate,
            EndDate = x.EndDate,
            RequestedDays = x.RequestedDays,
            ChargeableDays = x.ChargeableDays,
            Status = x.Status,
            Reason = x.Reason,
            AttachmentPath = x.AttachmentPath,
            CreatedAt = x.CreateAt,
            ApprovedAt = x.ApprovedAt,
            RejectionReason = x.RejectionReason
        }).ToList();

        return Result.Success(response);
    }
}