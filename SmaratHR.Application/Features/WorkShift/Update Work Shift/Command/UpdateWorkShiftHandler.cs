using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.WorkShifts.Errors;

namespace SmaratHR.Application.Features.WorkShifts.Commands.UpdateWorkShift;

public class UpdateWorkShiftCommandHandler
    : IRequestHandler<UpdateWorkShiftCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateWorkShiftCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        UpdateWorkShiftCommand request,
        CancellationToken cancellationToken)
    {
        var workShift = await _unitOfWork.WorkShifts
            .GetByIdAsync(
                request.Id,
                cancellationToken);

        if (workShift is null)
        {
            return Result.Failure(
                WorkShiftErrors.WorkShiftNotFound);
        }

        var exists = await _unitOfWork.WorkShifts
            .ExistsAsync(
                request.Id,
                request.Name,
                cancellationToken);

        if (exists)
        {
            return Result.Failure(
                WorkShiftErrors.WorkShiftAlreadyExists);
        }

        var sameTime = await _unitOfWork.WorkShifts
            .ExistsByTimeAsync(
                request.Id,
                request.StartTime,
                request.EndTime,
                cancellationToken);

        if (sameTime)
        {
            return Result.Failure(
                WorkShiftErrors.WorkShiftTimeAlreadyExists);
        }

        workShift.Name = request.Name.Trim();
        workShift.StartTime = request.StartTime;
        workShift.EndTime = request.EndTime;
        workShift.GracePeriodMinutes = request.GracePeriodMinutes;
        workShift.IsActive = request.IsActive;

        _unitOfWork.WorkShifts.Update(workShift);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}