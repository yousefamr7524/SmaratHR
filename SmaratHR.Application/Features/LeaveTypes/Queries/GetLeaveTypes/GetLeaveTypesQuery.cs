using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.LeaveTypes.Queries.GetLeaveTypes;

public record GetLeaveTypesQuery
    : IRequest<Result<List<LeaveTypeResponse>>>;