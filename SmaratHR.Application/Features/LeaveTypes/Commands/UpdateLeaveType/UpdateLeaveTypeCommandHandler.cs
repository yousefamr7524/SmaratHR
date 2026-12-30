using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.LeaveTypes.Errors;

namespace SmaratHR.Application.Features.LeaveTypes.Commands.UpdateLeaveType;

public class UpdateLeaveTypeCommandHandler
    : IRequestHandler<UpdateLeaveTypeCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateLeaveTypeCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        UpdateLeaveTypeCommand request,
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

        var exists = await _unitOfWork.LeaveTypes.GetByNameAsync(
            request.Name.Trim(),
            cancellationToken);

        if (exists is not null && exists.Id != request.Id)
        {
            return Result.Failure(
                LeaveTypeErrors.NameAlreadyExists);
        }

        leaveType.Name = request.Name.Trim();
        leaveType.Description = request.Description?.Trim();
        leaveType.DefaultDays = request.DefaultDays;
        leaveType.IsPaid = request.IsPaid;
        leaveType.RequiresAttachment = request.RequiresAttachment;
        leaveType.IsActive = request.IsActive;

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success();
    }
}