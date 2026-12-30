using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.PublicHolidays.Queries.GetPublicHolidays;

public class GetPublicHolidaysQueryHandler
    : IRequestHandler<GetPublicHolidaysQuery,
        Result<List<PublicHolidayResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetPublicHolidaysQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<PublicHolidayResponse>>> Handle(
        GetPublicHolidaysQuery request,
        CancellationToken cancellationToken)
    {
        var holidays = await _unitOfWork.PublicHolidays
            .GetAllAsync(cancellationToken);

        var response = holidays
            .Select(x => new PublicHolidayResponse
            {
                Id = x.Id,
                Name = x.Name,
                Date = x.Date,
                IsRecurring = x.IsRecurring
            })
            .ToList();

        return Result.Success(response);
    }
}