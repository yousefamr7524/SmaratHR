using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.LeaveTypes.Commands.UpdateLeaveType;

public record UpdateLeaveTypeCommand(
    int Id,
    string Name,
    string? Description,
    int DefaultDays,
    bool IsPaid,
    bool RequiresAttachment,
    bool IsActive
) : IRequest<Result>;