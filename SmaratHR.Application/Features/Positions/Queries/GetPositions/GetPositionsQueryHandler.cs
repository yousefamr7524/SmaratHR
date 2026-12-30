using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Positions.DTOs;

namespace SmaratHR.Application.Features.Positions.Queries.GetPositions;

public class GetPositionsQueryHandler
    : IRequestHandler<GetPositionsQuery, Result<List<PositionDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetPositionsQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<PositionDto>>> Handle(
        GetPositionsQuery request,
        CancellationToken cancellationToken)
    {
        var positions = await _unitOfWork.Positions
            .GetAllWithDepartmentAsync(cancellationToken);

        var result = positions
            .Select(x => new PositionDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                IsActive = x.IsActive,
                DepartmentId = x.DepartmentId,
                DepartmentName = x.Department.Name
            })
            .ToList();

        return Result.Success(result);
    }
}