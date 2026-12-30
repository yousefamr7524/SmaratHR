using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Positions.Errors;
using SmaratHR.Domain.Entity;

namespace SmaratHR.Application.Features.Positions.Commands.CreatePosition;

public class CreatePositionCommandHandler
    : IRequestHandler<CreatePositionCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreatePositionCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(
        CreatePositionCommand request,
        CancellationToken cancellationToken)
    {
        var departmentExists = await _unitOfWork.Departments.AnyAsync(
            x => x.Id == request.DepartmentId && x.IsActive,
            cancellationToken);

        if (!departmentExists)
        {
            return Result.Failure<int>(
                PositionErrors.InvalidDepartment);
        }

        var exists = await _unitOfWork.Positions.AnyAsync(
            x =>
                x.Name == request.Name.Trim()
                && x.DepartmentId == request.DepartmentId
                && x.IsActive,
            cancellationToken);

        if (exists)
        {
            return Result.Failure<int>(
                PositionErrors.AlreadyExists);
        }

        var position = new Position
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            DepartmentId = request.DepartmentId,
            IsActive = true
        };

        await _unitOfWork.Positions.AddAsync(
            position,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success(position.Id);
    }
}