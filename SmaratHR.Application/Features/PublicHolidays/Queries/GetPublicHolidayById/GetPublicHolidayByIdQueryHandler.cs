using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.PublicHolidays.Errors;

namespace SmaratHR.Application.Features.PublicHolidays.Queries.GetPublicHolidayById;

public class GetPublicHolidayByIdQueryHandler
    : IRequestHandler<GetPublicHolidayByIdQuery,
        Result<PublicHolidayDetailsResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetPublicHolidayByIdQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PublicHolidayDetailsResponse>> Handle(
        GetPublicHolidayByIdQuery request,
        CancellationToken cancellationToken)
    {
        var holiday = await _unitOfWork.PublicHolidays
            .GetByIdAsync(request.Id, cancellationToken);

        if (holiday is null)
        {
            return Result.Failure<PublicHolidayDetailsResponse>(
                PublicHolidayErrors.NotFound);
        }

        return Result.Success(
            new PublicHolidayDetailsResponse
            {
                Id = holiday.Id,
                Name = holiday.Name,
                Date = holiday.Date,
                IsRecurring = holiday.IsRecurring
            });
    }
}