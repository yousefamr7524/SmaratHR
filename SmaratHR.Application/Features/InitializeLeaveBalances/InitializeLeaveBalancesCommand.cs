using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.LeaveBalances.Commands.InitializeLeaveBalances;

public record InitializeLeaveBalancesCommand(
    int EmployeeId
) : IRequest<Result>;