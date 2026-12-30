using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.LeaveRequests.Commands.ApproveLeaveRequest;

public record ApproveLeaveRequestCommand(
    int LeaveRequestId
) : IRequest<Result>;