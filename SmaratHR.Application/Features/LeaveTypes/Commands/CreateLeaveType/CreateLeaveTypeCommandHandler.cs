using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.LeaveTypes.Errors;
using SmaratHR.Domain.Entities;

namespace SmaratHR.Application.Features.LeaveTypes.Commands.CreateLeaveType;

public class CreateLeaveTypeCommandHandler
    : IRequestHandler<CreateLeaveTypeCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateLeaveTypeCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(
        CreateLeaveTypeCommand request,
        CancellationToken cancellationToken)
    {
        var exists = await _unitOfWork.LeaveTypes.GetByNameAsync(
            request.Name.Trim(),
            cancellationToken);

        if (exists is not null)
        {
            return Result.Failure<int>(
                LeaveTypeErrors.NameAlreadyExists);
        }

        var leaveType = new LeaveType
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            DefaultDays = request.DefaultDays,
            IsPaid = request.IsPaid,
            RequiresAttachment = request.RequiresAttachment,
            IsActive = true
        };

        await _unitOfWork.LeaveTypes.AddAsync(
            leaveType,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success(leaveType.Id);
    }
}