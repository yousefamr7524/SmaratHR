using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Positions.DTOs;
using SmaratHR.Application.Features.Positions.Errors;

namespace SmaratHR.Application.Features.Positions.Queries.GetPositionById;

public class GetPositionByIdQueryHandler
    : IRequestHandler<GetPositionByIdQuery, Result<PositionDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetPositionByIdQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PositionDto>> Handle(
        GetPositionByIdQuery request,
        CancellationToken cancellationToken)
    {
        var position = await _unitOfWork.Positions
            .GetByIdWithDepartmentAsync(
                request.Id,
                cancellationToken);

        if (position is null)
        {
            return Result.Failure<PositionDto>(
                PositionErrors.NotFound);
        }

        var result = new PositionDto
        {
            Id = position.Id,
            Name = position.Name,
            Description = position.Description,
            IsActive = position.IsActive,
            DepartmentId = position.DepartmentId,
            DepartmentName = position.Department.Name
        };

        return Result.Success(result);
    }
}