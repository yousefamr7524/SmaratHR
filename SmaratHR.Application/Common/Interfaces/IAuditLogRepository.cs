using SmaratHR.Domain.Entities;

namespace SmaratHR.Application.Common.Interfaces;

public interface IAuditLogRepository
{
    Task<(IReadOnlyList<AuditLog> Items, int TotalCount)> GetPagedAsync(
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
        CancellationToken cancellationToken);
}