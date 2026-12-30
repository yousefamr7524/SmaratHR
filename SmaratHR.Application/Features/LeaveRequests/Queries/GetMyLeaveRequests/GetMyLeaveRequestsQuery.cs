using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.LeaveRequests.Queries.GetMyLeaveRequests;

public record GetMyLeaveRequestsQuery
    : IRequest<Result<List<GetMyLeaveRequestsResponse>>>;