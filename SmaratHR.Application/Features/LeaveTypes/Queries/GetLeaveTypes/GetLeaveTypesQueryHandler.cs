using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.LeaveTypes.Queries.GetLeaveTypes;

public class GetLeaveTypesQueryHandler
    : IRequestHandler<GetLeaveTypesQuery, Result<List<LeaveTypeResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetLeaveTypesQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<LeaveTypeResponse>>> Handle(
        GetLeaveTypesQuery request,
        CancellationToken cancellationToken)
    {
        var leaveTypes = await _unitOfWork.LeaveTypes.GetAllAsync(
            cancellationToken);

        var response = leaveTypes
            .OrderBy(x => x.Name)
            .Select(x => new LeaveTypeResponse
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                DefaultDays = x.DefaultDays,
                IsPaid = x.IsPaid,
                RequiresAttachment = x.RequiresAttachment,
                IsActive = x.IsActive
            })
            .ToList();

        return Result.Success(response);
    }
}