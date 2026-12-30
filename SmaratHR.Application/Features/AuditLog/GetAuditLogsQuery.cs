using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.AuditLogs.Queries.GetAuditLogs;

public class GetAuditLogsQuery
    : IRequest<Result<PaginatedResponse<AuditLogDto>>>
{
    public int PageNumber { get; init; } = 1;

    public int PageSize { get; init; } = 10;

    public string? Search { get; init; }

    public string? Action { get; init; }

    public string? EntityName { get; init; }

    public string? EntityId { get; init; }

    public string? UserId { get; init; }

    public DateTime? FromDate { get; init; }

    public DateTime? ToDate { get; init; }

    public string? SortBy { get; init; } = "CreatedAt";

    public string? SortDirection { get; init; } = "desc";
}