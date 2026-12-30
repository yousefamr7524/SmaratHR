using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Attendances.Queries.GetEmployeeAttendance;

public sealed record GetEmployeeAttendanceQuery(
    int EmployeeId)
    : IRequest<Result<List<GetEmployeeAttendanceResponse>>>;