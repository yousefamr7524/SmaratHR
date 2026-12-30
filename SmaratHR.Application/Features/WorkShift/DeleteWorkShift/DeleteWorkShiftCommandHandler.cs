using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.WorkShifts.Errors;

namespace SmaratHR.Application.Features.WorkShifts.Commands.DeleteWorkShift;

public class DeleteWorkShiftCommandHandler
    : IRequestHandler<DeleteWorkShiftCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteWorkShiftCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        DeleteWorkShiftCommand request,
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

        var hasEmployees = await _unitOfWork.WorkShifts
            .HasEmployeesAsync(
                request.Id,
                cancellationToken);

        if (hasEmployees)
        {
            return Result.Failure(
                WorkShiftErrors.WorkShiftInUse);
        }

        _unitOfWork.WorkShifts.Delete(workShift);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}