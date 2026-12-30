using FluentValidation;

namespace SmaratHR.Application.Features.SalaryStructures.Commands.DeleteSalaryStructure;

public class DeleteSalaryStructureCommandValidator
    : AbstractValidator<DeleteSalaryStructureCommand>
{
    public DeleteSalaryStructureCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);
    }
}