using FluentValidation;

namespace SmaratHR.Application.Features.WorkShifts.Commands.UpdateWorkShift;

public class UpdateWorkShiftCommandValidator
    : AbstractValidator<UpdateWorkShiftCommand>
{
    public UpdateWorkShiftCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.GracePeriodMinutes)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x)
            .Must(x => x.StartTime != x.EndTime)
            .WithMessage("Start time and end time cannot be the same.");
    }
}