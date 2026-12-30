using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.LeaveRequests.Queries.GetPendingLeaveRequests;

public class GetPendingLeaveRequestsQueryHandler
    : IRequestHandler<GetPendingLeaveRequestsQuery,
        Result<List<GetPendingLeaveRequestsResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetPendingLeaveRequestsQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<GetPendingLeaveRequestsResponse>>> Handle(
        GetPendingLeaveRequestsQuery request,
        CancellationToken cancellationToken)
    {
        var requests = await _unitOfWork.LeaveRequests
            .GetPendingRequestsAsync(cancellationToken);

        var response = requests.Select(x => new GetPendingLeaveRequestsResponse
        {
            Id = x.Id,
            EmployeeCode = x.Employee.EmployeeCode,
            EmployeeName = $"{x.Employee.FirstName} {x.Employee.LastName}",
            Department = x.Employee.Department.Name,
            Position = x.Employee.Position.Name,
            LeaveType = x.LeaveType.Name,
            StartDate = x.StartDate,
            EndDate = x.EndDate,
            RequestedDays = x.RequestedDays,
            ChargeableDays = x.ChargeableDays,
            Reason = x.Reason,
            AttachmentPath = x.AttachmentPath,
            Status = x.Status,
            CreatedAt = x.CreateAt
        }).ToList();

        return Result.Success(response);
    }
}