using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.LeaveBalances.Commands.CarryForwardLeaveBalances;

public sealed record CarryForwardLeaveBalancesCommand(
    int Year,
    int CarryForwardLimit)
    : IRequest<Result>;