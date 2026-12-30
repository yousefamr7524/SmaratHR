using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.SalaryStructures.Queries.GetSalaryStructureById;

public sealed record GetSalaryStructureByIdQuery(
    int Id)
    : IRequest<Result<GetSalaryStructureByIdResponse>>;