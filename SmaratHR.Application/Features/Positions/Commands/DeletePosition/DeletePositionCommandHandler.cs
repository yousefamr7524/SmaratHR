using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Positions.Errors;

namespace SmaratHR.Application.Features.Positions.Commands.DeletePosition;

public class DeletePositionCommandHandler
    : IRequestHandler<DeletePositionCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeletePositionCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        DeletePositionCommand request,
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

        var hasEmployees = await _unitOfWork.Employees.AnyAsync(
            x => x.PositionId == request.Id,
            cancellationToken);

        if (hasEmployees)
        {
            return Result.Failure(
                PositionErrors.InUse);
        }

        position.IsActive = false;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}