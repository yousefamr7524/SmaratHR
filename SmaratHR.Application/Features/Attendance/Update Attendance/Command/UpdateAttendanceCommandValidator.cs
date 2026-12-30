using FluentValidation;

namespace SmaratHR.Application.Features.Attendances.Commands.UpdateAttendance;

public class UpdateAttendanceCommandValidator
    : AbstractValidator<UpdateAttendanceCommand>
{
    public UpdateAttendanceCommandValidator()
    {
        RuleFor(x => x.AttendanceId)
            .GreaterThan(0);

        RuleFor(x => x.CheckInTime)
            .NotEmpty();

        RuleFor(x => x.CheckOutTime)
            .GreaterThan(x => x.CheckInTime)
            .When(x => x.CheckOutTime.HasValue)
            .WithMessage("Check out time must be after check in time.");
    }
}