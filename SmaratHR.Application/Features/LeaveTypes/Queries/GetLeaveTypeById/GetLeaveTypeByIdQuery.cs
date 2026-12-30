using MediatR;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.LeaveTypes.Queries.GetLeaveTypes;

namespace SmaratHR.Application.Features.LeaveTypes.Queries.GetLeaveTypeById;

public record GetLeaveTypeByIdQuery(
    int Id
) : IRequest<Result<LeaveTypeResponse>>;