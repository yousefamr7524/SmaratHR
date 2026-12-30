using Microsoft.EntityFrameworkCore;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Domain.Entity;

namespace SmaratHR.Infrastructure.Persistence.Repositories;

public class PositionRepository
    : Repository<Position>, IPositionRepository
{
    public PositionRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<Position?> GetByNameAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(
            x => x.Name == name,
            cancellationToken);
    }

    public async Task<List<Position>> GetAllWithDepartmentAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Department)
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Position?> GetByIdWithDepartmentAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Department)
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }
    public async Task<int> GetTotalPositionsAsync(
    CancellationToken cancellationToken = default)
    {
        return await _dbSet.CountAsync(cancellationToken);
    }
}