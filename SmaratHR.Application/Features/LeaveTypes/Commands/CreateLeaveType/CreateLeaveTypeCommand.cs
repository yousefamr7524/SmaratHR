using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.LeaveTypes.Commands.CreateLeaveType;

public record CreateLeaveTypeCommand(
    string Name,
    string? Description,
    int DefaultDays,
    bool IsPaid,
    bool RequiresAttachment
) : IRequest<Result<int>>;