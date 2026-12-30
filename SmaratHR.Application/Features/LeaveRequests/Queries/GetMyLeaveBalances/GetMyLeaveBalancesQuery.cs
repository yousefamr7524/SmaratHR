using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.LeaveBalances.Queries.GetMyLeaveBalances;

public record GetMyLeaveBalancesQuery
    : IRequest<Result<List<GetMyLeaveBalancesResponse>>>;