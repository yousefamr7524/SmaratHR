using FluentValidation;

namespace SmaratHR.Application.Features.Attendances.Commands.DeleteAttendance;

public class DeleteAttendanceCommandValidator
    : AbstractValidator<DeleteAttendanceCommand>
{
    public DeleteAttendanceCommandValidator()
    {
        RuleFor(x => x.AttendanceId)
            .GreaterThan(0);
    }
}