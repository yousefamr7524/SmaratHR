using Microsoft.EntityFrameworkCore;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Domain.Entities;

namespace SmaratHR.Infrastructure.Persistence.Repositories;

public class PublicHolidayRepository
    : Repository<PublicHoliday>, IPublicHolidayRepository
{
    public PublicHolidayRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<List<PublicHoliday>> GetBetweenDatesAsync(
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(x => x.Date >= startDate &&
                        x.Date <= endDate)
            .ToListAsync(cancellationToken);
    }
    public async Task<int> CountBetweenDatesAsync(
    DateOnly startDate,
    DateOnly endDate,
    CancellationToken cancellationToken = default)
    {
        return await _dbSet.CountAsync(
            x => x.Date >= startDate &&
                 x.Date <= endDate,
            cancellationToken);
    }
    public async Task<bool> ExistsByDateAsync(
    DateOnly date,
    CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(
            x => x.Date == date,
            cancellationToken);
    }
    public async Task<bool> ExistsByDateAsync(
    int excludeId,
    DateOnly date,
    CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(
            x => x.Id != excludeId &&
                 x.Date == date,
            cancellationToken);
    }
    public async Task<List<PublicHoliday>> GetAllAsync(
    CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .OrderBy(x => x.Date)
            .ToListAsync(cancellationToken);
    }
}