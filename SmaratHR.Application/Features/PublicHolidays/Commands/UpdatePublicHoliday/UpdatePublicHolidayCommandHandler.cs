using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.PublicHolidays.Errors;

namespace SmaratHR.Application.Features.PublicHolidays.Commands.UpdatePublicHoliday;

public class UpdatePublicHolidayCommandHandler
    : IRequestHandler<UpdatePublicHolidayCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePublicHolidayCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        UpdatePublicHolidayCommand request,
        CancellationToken cancellationToken)
    {
        var holiday = await _unitOfWork.PublicHolidays
            .GetByIdAsync(
                request.Id,
                cancellationToken);

        if (holiday is null)
        {
            return Result.Failure(
                PublicHolidayErrors.NotFound);
        }

        var exists = await _unitOfWork.PublicHolidays
            .ExistsByDateAsync(
                request.Id,
                request.Date,
                cancellationToken);

        if (exists)
        {
            return Result.Failure(
                PublicHolidayErrors.DuplicateDate);
        }

        holiday.Name = request.Name.Trim();
        holiday.Date = request.Date;
        holiday.IsRecurring = request.IsRecurring;

        _unitOfWork.PublicHolidays.Update(holiday);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}