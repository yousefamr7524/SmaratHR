using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Attendances.Errors;

namespace SmaratHR.Application.Features.Attendances.Commands.DeleteAttendance;

public class DeleteAttendanceCommandHandler
    : IRequestHandler<DeleteAttendanceCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteAttendanceCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        DeleteAttendanceCommand request,
        CancellationToken cancellationToken)
    {
        var attendance = await _unitOfWork.Attendances
            .GetByIdAsync(
                request.AttendanceId,
                cancellationToken);

        if (attendance is null)
        {
            return Result.Failure(
                AttendanceErrors.AttendanceNotFound);
        }

        _unitOfWork.Attendances.Delete(attendance);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success();
    }
}