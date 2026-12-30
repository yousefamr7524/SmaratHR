using FluentValidation;

namespace SmaratHR.Application.Features.WorkShifts.Commands.DeleteWorkShift;

public class DeleteWorkShiftCommandValidator
    : AbstractValidator<DeleteWorkShiftCommand>
{
    public DeleteWorkShiftCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);
    }
}