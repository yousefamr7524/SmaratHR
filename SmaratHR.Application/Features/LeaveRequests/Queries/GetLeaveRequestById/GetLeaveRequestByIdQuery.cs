using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.LeaveRequests.Queries.GetLeaveRequestById;

public record GetLeaveRequestByIdQuery(
    int LeaveRequestId
) : IRequest<Result<GetLeaveRequestByIdResponse>>;