using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Dashboard.Queries.GetHRDashboard;

public record GetHRDashboardQuery
    : IRequest<Result<GetHRDashboardResponse>>;