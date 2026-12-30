using FluentValidation;

namespace SmaratHR.Application.Features.WorkShifts.Commands.CreateWorkShift;

public class CreateWorkShiftCommandValidator
    : AbstractValidator<CreateWorkShiftCommand>
{
    public CreateWorkShiftCommandValidator()
    {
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