using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.LeaveBalances.Queries.GetEmployeeLeaveBalances;

public sealed record GetEmployeeLeaveBalancesQuery(
    int EmployeeId)
    : IRequest<Result<List<EmployeeLeaveBalanceResponse>>>;