using Microsoft.EntityFrameworkCore;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Domain.Entities;

namespace SmaratHR.Infrastructure.Persistence.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly ApplicationDbContext _context;

    public AuditLogRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(IReadOnlyList<AuditLog> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? search,
        string? action,
        string? entityName,
        string? entityId,
        string? userId,
        DateTime? fromDate,
        DateTime? toDate,
        string? sortBy,
        string? sortDirection,
        CancellationToken cancellationToken)
    {
        var query = _context.AuditLogs
            .AsNoTracking()
            .AsQueryable();

        // ============================
        // Search
        // ============================

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.Action.Contains(search) ||
                x.EntityName.Contains(search) ||
                (x.EntityId != null && x.EntityId.Contains(search)) ||
                (x.UserId != null && x.UserId.Contains(search)));
        }

        // ============================
        // Filters
        // ============================

        if (!string.IsNullOrWhiteSpace(action))
        {
            query = query.Where(x =>
                x.Action == action);
        }

        if (!string.IsNullOrWhiteSpace(entityName))
        {
            query = query.Where(x =>
                x.EntityName == entityName);
        }

        if (!string.IsNullOrWhiteSpace(entityId))
        {
            query = query.Where(x =>
                x.EntityId == entityId);
        }

        if (!string.IsNullOrWhiteSpace(userId))
        {
            query = query.Where(x =>
                x.UserId == userId);
        }

        if (fromDate.HasValue)
        {
            query = query.Where(x =>
                x.CreatedAt >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            var endDate = toDate.Value.Date.AddDays(1);

            query = query.Where(x =>
                x.CreatedAt < endDate);
        }

     

        var totalCount = await query.CountAsync(
            cancellationToken);

        

        var isDescending =
            string.Equals(
                sortDirection,
                "desc",
                StringComparison.OrdinalIgnoreCase);

        query = sortBy?.ToLower() switch
        {
            "action" => isDescending
                ? query.OrderByDescending(x => x.Action)
                : query.OrderBy(x => x.Action),

            "entityname" => isDescending
                ? query.OrderByDescending(x => x.EntityName)
                : query.OrderBy(x => x.EntityName),

            "entityid" => isDescending
                ? query.OrderByDescending(x => x.EntityId)
                : query.OrderBy(x => x.EntityId),

            "userid" => isDescending
                ? query.OrderByDescending(x => x.UserId)
                : query.OrderBy(x => x.UserId),

            "createdat" => isDescending
                ? query.OrderByDescending(x => x.CreatedAt)
                : query.OrderBy(x => x.CreatedAt),

            _ => query.OrderByDescending(x => x.CreatedAt)
        };

     

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}