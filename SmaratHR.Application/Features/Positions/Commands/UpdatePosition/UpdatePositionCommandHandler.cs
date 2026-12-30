using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Positions.Errors;

namespace SmaratHR.Application.Features.Positions.Commands.UpdatePosition;

public class UpdatePositionCommandHandler
    : IRequestHandler<UpdatePositionCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePositionCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        UpdatePositionCommand request,
        CancellationToken cancellationToken)
    {
        var position = await _unitOfWork.Positions.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (position is null)
        {
            return Result.Failure(
                PositionErrors.NotFound);
        }

        var departmentExists = await _unitOfWork.Departments.AnyAsync(
            x => x.Id == request.DepartmentId && x.IsActive,
            cancellationToken);

        if (!departmentExists)
        {
            return Result.Failure(
                PositionErrors.InvalidDepartment);
        }

        var exists = await _unitOfWork.Positions.AnyAsync(
            x =>
                x.Id != request.Id &&
                x.Name == request.Name.Trim() &&
                x.DepartmentId == request.DepartmentId &&
                x.IsActive,
            cancellationToken);

        if (exists)
        {
            return Result.Failure(
                PositionErrors.AlreadyExists);
        }

        position.Name = request.Name.Trim();
        position.Description = request.Description?.Trim();
        position.DepartmentId = request.DepartmentId;

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success();
    }
}