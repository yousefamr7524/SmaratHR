using SmaratHR.Domain.Entities;

namespace SmaratHR.Application.Common.Interfaces;

public interface IPublicHolidayRepository
    : IRepository<PublicHoliday>
{
    Task<List<PublicHoliday>> GetBetweenDatesAsync(
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default);
    Task<int> CountBetweenDatesAsync(
    DateOnly startDate,
    DateOnly endDate,
    CancellationToken cancellationToken = default);
    Task<bool> ExistsByDateAsync(
    DateOnly date,
    CancellationToken cancellationToken = default);
    Task<bool> ExistsByDateAsync(
    int excludeId,
    DateOnly date,
    CancellationToken cancellationToken = default);
    Task<List<PublicHoliday>> GetAllAsync(
    CancellationToken cancellationToken = default);
}