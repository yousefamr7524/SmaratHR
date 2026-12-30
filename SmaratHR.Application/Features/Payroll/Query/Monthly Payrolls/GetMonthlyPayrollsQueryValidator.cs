using FluentValidation;

namespace SmaratHR.Application.Features.Payrolls.Queries.GetMonthlyPayrolls;

public class GetMonthlyPayrollsQueryValidator
    : AbstractValidator<GetMonthlyPayrollsQuery>
{
    public GetMonthlyPayrollsQueryValidator()
    {
        RuleFor(x => x.Year)
            .GreaterThan(2020);

        RuleFor(x => x.Month)
            .InclusiveBetween(1, 12);
    }
}