using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Dashboard.Queries.GetEmployeeDashboard;

public record GetEmployeeDashboardQuery
    : IRequest<Result<GetEmployeeDashboardResponse>>;