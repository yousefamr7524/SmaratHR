using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.WorkShifts.Errors;
using SmaratHR.Application.Features.WorkShifts.GetWorkShifts;

namespace SmaratHR.Application.Features.WorkShifts.GetWorkShiftById;

public class GetWorkShiftByIdQueryHandler
    : IRequestHandler<GetWorkShiftByIdQuery, Result<WorkShiftResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetWorkShiftByIdQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<WorkShiftResponse>> Handle(
        GetWorkShiftByIdQuery request,
        CancellationToken cancellationToken)
    {
        var workShift = await _unitOfWork.WorkShifts
            .GetByIdAsync(request.Id, cancellationToken);

        if (workShift is null)
        {
            return Result.Failure<WorkShiftResponse>(
                WorkShiftErrors.WorkShiftNotFound);
        }

        var response = new WorkShiftResponse(
            workShift.Id,
            workShift.Name,
            workShift.StartTime,
            workShift.EndTime,
            workShift.GracePeriodMinutes,
            workShift.IsActive);

        return Result.Success(response);
    }
}