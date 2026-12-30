using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.PublicHolidays.Errors;

namespace SmaratHR.Application.Features.PublicHolidays.Commands.DeletePublicHoliday;

public class DeletePublicHolidayCommandHandler
    : IRequestHandler<DeletePublicHolidayCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeletePublicHolidayCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        DeletePublicHolidayCommand request,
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

        _unitOfWork.PublicHolidays.Delete(holiday);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}