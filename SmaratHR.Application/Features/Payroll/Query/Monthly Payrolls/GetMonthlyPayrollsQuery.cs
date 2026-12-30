using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Payrolls.Queries.GetMonthlyPayrolls;

public sealed record GetMonthlyPayrollsQuery(
    int Year,
    int Month)
    : IRequest<Result<List<GetMonthlyPayrollsResponse>>>;