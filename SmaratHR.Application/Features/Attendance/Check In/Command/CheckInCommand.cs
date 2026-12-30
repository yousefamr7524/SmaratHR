using MediatR;
using SmaratHR.Application.Common.Results;

public sealed record CheckInCommand(
    int EmployeeId,
    DateTime CheckInTime)
    : IRequest<Result>;