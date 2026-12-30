using MediatR;
using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.AuditLogs.Queries.GetAuditLogs;

public class GetAuditLogsQueryHandler
    : IRequestHandler<
        GetAuditLogsQuery,
        Result<PaginatedResponse<AuditLogDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAuditLogsQueryHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PaginatedResponse<AuditLogDto>>> Handle(
        GetAuditLogsQuery request,
        CancellationToken cancellationToken)
    {
        var (auditLogs, totalCount) =
            await _unitOfWork.AuditLogs.GetPagedAsync(
                request.PageNumber,
                request.PageSize,
                request.Search,
                request.Action,
                request.EntityName,
                request.EntityId,
                request.UserId,
                request.FromDate,
                request.ToDate,
                request.SortBy,
                request.SortDirection,
                cancellationToken);

        var auditLogDtos = auditLogs
            .Select(x => new AuditLogDto
            {
                Id = x.Id,

                UserId = x.UserId,

                Action = x.Action,

                EntityName = x.EntityName,

                EntityId = x.EntityId,

                OldValues = x.OldValues,

                NewValues = x.NewValues,

                IpAddress = x.IpAddress,

                UserAgent = x.UserAgent,

                CreatedAt = x.CreatedAt
            })
            .ToList();

        var response = new PaginatedResponse<AuditLogDto>
        {
            Success = true,

            Message = "Audit logs retrieved successfully.",

            Data = auditLogDtos,

            PageNumber = request.PageNumber,

            PageSize = request.PageSize,

            TotalCount = totalCount,

            TotalPages = (int)Math.Ceiling(
                totalCount / (double)request.PageSize)
        };

        return Result.Success(response);
    }
}