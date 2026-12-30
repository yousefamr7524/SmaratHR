using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.WorkShifts.GetWorkShifts;

public class GetWorkShiftsQueryHandler
    : IRequestHandler<GetWorkShiftsQuery, Result<List<WorkShiftResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetWorkShiftsQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<WorkShiftResponse>>> Handle(
        GetWorkShiftsQuery request,
        CancellationToken cancellationToken)
    {
        var workShifts = await _unitOfWork.WorkShifts
            .GetAllAsync(cancellationToken);

        var response = workShifts
            .OrderBy(x => x.StartTime)
            .Select(x => new WorkShiftResponse(
                x.Id,
                x.Name,
                x.StartTime,
                x.EndTime,
                x.GracePeriodMinutes,
                x.IsActive))
            .ToList();

        return Result.Success(response);
    }
}