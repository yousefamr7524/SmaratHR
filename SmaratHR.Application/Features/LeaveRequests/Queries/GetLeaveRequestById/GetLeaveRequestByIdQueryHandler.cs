using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.LeaveRequests.Errors;

namespace SmaratHR.Application.Features.LeaveRequests.Queries.GetLeaveRequestById;

public class GetLeaveRequestByIdQueryHandler
    : IRequestHandler<GetLeaveRequestByIdQuery,
        Result<GetLeaveRequestByIdResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetLeaveRequestByIdQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<GetLeaveRequestByIdResponse>> Handle(
        GetLeaveRequestByIdQuery request,
        CancellationToken cancellationToken)
    {
        var leaveRequest = await _unitOfWork.LeaveRequests
            .GetDetailsByIdAsync(
                request.LeaveRequestId,
                cancellationToken);

        if (leaveRequest is null)
        {
            return Result.Failure<GetLeaveRequestByIdResponse>(
                LeaveRequestErrors.NotFound);
        }

        var response = new GetLeaveRequestByIdResponse
        {
            Id = leaveRequest.Id,
            EmployeeCode = leaveRequest.Employee.EmployeeCode,
            EmployeeName = $"{leaveRequest.Employee.FirstName} {leaveRequest.Employee.LastName}",
            Department = leaveRequest.Employee.Department.Name,
            Position = leaveRequest.Employee.Position.Name,
            LeaveType = leaveRequest.LeaveType.Name,
            StartDate = leaveRequest.StartDate,
            EndDate = leaveRequest.EndDate,
            RequestedDays = leaveRequest.RequestedDays,
            ChargeableDays = leaveRequest.ChargeableDays,
            Reason = leaveRequest.Reason,
            AttachmentPath = leaveRequest.AttachmentPath,
            Status = leaveRequest.Status,
            CreatedAt = leaveRequest.CreateAt,
            ApprovedAt = leaveRequest.ApprovedAt,
            ApprovedBy = leaveRequest.ApprovedBy is null
                ? null
                : $"{leaveRequest.ApprovedBy.FirstName} {leaveRequest.ApprovedBy.LastName}",
            RejectionReason = leaveRequest.RejectionReason
        };

        return Result.Success(response);
    }
}