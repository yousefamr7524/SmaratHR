using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.WorkShifts.Errors;
using SmaratHR.Domain.Entities;

namespace SmaratHR.Application.Features.WorkShifts.Commands.CreateWorkShift;

public class CreateWorkShiftCommandHandler
    : IRequestHandler<CreateWorkShiftCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateWorkShiftCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(
        CreateWorkShiftCommand request,
        CancellationToken cancellationToken)
    {
        var exists = await _unitOfWork.WorkShifts
            .ExistsAsync(
                request.Name,
                cancellationToken);

        if (exists)
        {
            return Result.Failure<int>(
                WorkShiftErrors.WorkShiftAlreadyExists);
        }

        var sameTime = await _unitOfWork.WorkShifts
            .ExistsByTimeAsync(
                request.StartTime,
                request.EndTime,
                cancellationToken);

        if (sameTime)
        {
            return Result.Failure<int>(
                WorkShiftErrors.WorkShiftTimeAlreadyExists);
        }

        var workShift = new WorkShift
        {
            Name = request.Name.Trim(),
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            GracePeriodMinutes = request.GracePeriodMinutes,
            IsActive = true
        };

        await _unitOfWork.WorkShifts
            .AddAsync(
                workShift,
                cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(workShift.Id);
    }
}