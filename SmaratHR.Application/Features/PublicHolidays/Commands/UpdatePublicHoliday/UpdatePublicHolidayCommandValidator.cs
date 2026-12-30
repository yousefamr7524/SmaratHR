using FluentValidation;

namespace SmaratHR.Application.Features.PublicHolidays.Commands.UpdatePublicHoliday;

public class UpdatePublicHolidayCommandValidator
    : AbstractValidator<UpdatePublicHolidayCommand>
{
    public UpdatePublicHolidayCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Date)
            .NotEmpty();
    }
}