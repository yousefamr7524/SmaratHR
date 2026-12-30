using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Attendances.Queries.GetMyAttendance;

public sealed record GetMyAttendanceQuery()
    : IRequest<Result<List<GetMyAttendanceResponse>>>;