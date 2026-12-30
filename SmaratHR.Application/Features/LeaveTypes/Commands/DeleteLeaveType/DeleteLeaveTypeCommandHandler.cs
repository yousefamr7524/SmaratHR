using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.LeaveTypes.Errors;

namespace SmaratHR.Application.Features.LeaveTypes.Commands.DeleteLeaveType;

public class DeleteLeaveTypeCommandHandler
    : IRequestHandler<DeleteLeaveTypeCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteLeaveTypeCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        DeleteLeaveTypeCommand request,
        CancellationToken cancellationToken)
    {
        var leaveType = await _unitOfWork.LeaveTypes.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (leaveType is null)
        {
            return Result.Failure(
                LeaveTypeErrors.NotFound);
        }

        var isInUse = await _unitOfWork.LeaveTypes.IsInUseAsync(
            request.Id,
            cancellationToken);

        if (isInUse)
        {
            return Result.Failure(
                LeaveTypeErrors.CannotDelete);
        }

        _unitOfWork.LeaveTypes.Delete(leaveType);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success();
    }
}