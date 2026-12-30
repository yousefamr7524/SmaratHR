using FluentValidation;

namespace SmaratHR.Application.Features.PublicHolidays.Commands.CreatePublicHoliday;

public class CreatePublicHolidayCommandValidator
    : AbstractValidator<CreatePublicHolidayCommand>
{
    public CreatePublicHolidayCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Date)
            .NotEmpty();

       
    }
}