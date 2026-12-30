using FluentValidation;

namespace SmaratHR.Application.Features.Departments.Commands.CreateDepartment;

public class CreateDepartmentCommandValidator
    : AbstractValidator<CreateDepartmentCommand>
{
    public CreateDepartmentCommandValidator()
    {
        RuleFor(x => x.Name)
     .Must(name => !string.IsNullOrWhiteSpace(name))
     .WithMessage("Department name is required.")
     .MaximumLength(100)
     .WithMessage("Department name must not exceed 100 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("Description must not exceed 500 characters.");
    }
}