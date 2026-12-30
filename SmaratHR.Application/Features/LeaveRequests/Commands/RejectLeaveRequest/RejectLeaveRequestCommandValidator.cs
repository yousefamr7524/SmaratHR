using FluentValidation;

namespace SmaratHR.Application.Features.LeaveRequests.Commands.RejectLeaveRequest;

public class RejectLeaveRequestCommandValidator
    : AbstractValidator<RejectLeaveRequestCommand>
{
    public RejectLeaveRequestCommandValidator()
    {
        RuleFor(x => x.LeaveRequestId)
            .GreaterThan(0);

        RuleFor(x => x.RejectionReason)
            .NotEmpty()
            .MaximumLength(500);
    }
}