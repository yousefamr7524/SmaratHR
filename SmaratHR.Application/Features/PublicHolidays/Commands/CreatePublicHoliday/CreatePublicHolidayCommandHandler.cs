using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.PublicHolidays.Errors;
using SmaratHR.Domain.Entities;

namespace SmaratHR.Application.Features.PublicHolidays.Commands.CreatePublicHoliday;

public class CreatePublicHolidayCommandHandler
    : IRequestHandler<CreatePublicHolidayCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreatePublicHolidayCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(
        CreatePublicHolidayCommand request,
        CancellationToken cancellationToken)
    {
        var exists = await _unitOfWork.PublicHolidays
            .ExistsByDateAsync(
                request.Date,
                cancellationToken);

        if (exists)
        {
            return Result.Failure<int>(
                PublicHolidayErrors.DuplicateDate);
        }

        var holiday = new PublicHoliday
        {
            Name = request.Name.Trim(),
            Date = request.Date,
            IsRecurring = request.IsRecurring
        };

        await _unitOfWork.PublicHolidays.AddAsync(
            holiday,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return Result.Success(holiday.Id);
    }
}