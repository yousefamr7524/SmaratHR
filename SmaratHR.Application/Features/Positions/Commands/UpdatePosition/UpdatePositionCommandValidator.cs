using FluentValidation;

namespace SmaratHR.Application.Features.Positions.Commands.UpdatePosition;

public class UpdatePositionCommandValidator
    : AbstractValidator<UpdatePositionCommand>
{
    public UpdatePositionCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Description)
            .MaximumLength(500);

        RuleFor(x => x.DepartmentId)
            .GreaterThan(0);
    }
}