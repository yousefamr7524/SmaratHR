using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.LeaveTypes.Errors;
using SmaratHR.Application.Features.LeaveTypes.Queries.GetLeaveTypes;

namespace SmaratHR.Application.Features.LeaveTypes.Queries.GetLeaveTypeById;

public class GetLeaveTypeByIdQueryHandler
    : IRequestHandler<GetLeaveTypeByIdQuery, Result<LeaveTypeResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetLeaveTypeByIdQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<LeaveTypeResponse>> Handle(
        GetLeaveTypeByIdQuery request,
        CancellationToken cancellationToken)
    {
        var leaveType = await _unitOfWork.LeaveTypes.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (leaveType is null)
        {
            return Result.Failure<LeaveTypeResponse>(
                LeaveTypeErrors.NotFound);
        }

        var response = new LeaveTypeResponse
        {
            Id = leaveType.Id,
            Name = leaveType.Name,
            Description = leaveType.Description,
            DefaultDays = leaveType.DefaultDays,
            IsPaid = leaveType.IsPaid,
            RequiresAttachment = leaveType.RequiresAttachment,
            IsActive = leaveType.IsActive
        };

        return Result.Success(response);
    }
}