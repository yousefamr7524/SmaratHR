using MediatR;
using SmaratHR.Application.Common.Results;

public sealed record CheckOutCommand(
    int EmployeeId,
    DateTime CheckOutTime)
    : IRequest<Result>;