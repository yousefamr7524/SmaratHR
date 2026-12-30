using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.LeaveRequests.Queries.GetPendingLeaveRequests;

public record GetPendingLeaveRequestsQuery
    : IRequest<Result<List<GetPendingLeaveRequestsResponse>>>;