using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.SalaryStructures.Queries.GetSalaryStructures;

public sealed record GetSalaryStructuresQuery()
    : IRequest<Result<List<GetSalaryStructuresResponse>>>;