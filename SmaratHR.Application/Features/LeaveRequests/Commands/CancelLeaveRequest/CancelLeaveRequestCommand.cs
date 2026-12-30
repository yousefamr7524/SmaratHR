using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.LeaveRequests.Commands.CancelLeaveRequest;

public record CancelLeaveRequestCommand(
    int LeaveRequestId
) : IRequest<Result>;