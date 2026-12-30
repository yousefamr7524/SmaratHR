using MediatR;
using SmaratHR.Application.Common.Results;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Application.Features.LeaveBalances.Commands.AdjustLeaveBalance;

public sealed record AdjustLeaveBalanceCommand(
    int EmployeeId,
    int LeaveTypeId,
    int Days,
    LeaveBalanceAdjustmentType AdjustmentType)
    : IRequest<Result>;