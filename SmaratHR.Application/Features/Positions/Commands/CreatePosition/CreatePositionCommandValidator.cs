using FluentValidation;

namespace SmaratHR.Application.Features.Positions.Commands.CreatePosition;

public class CreatePositionCommandValidator
    : AbstractValidator<CreatePositionCommand>
{
    public CreatePositionCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Description)
            .MaximumLength(500);

        RuleFor(x => x.DepartmentId)
            .GreaterThan(0);
    }
}