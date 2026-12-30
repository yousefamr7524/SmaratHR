using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Employee.Command.Delete;

public record DeleteEmployeeCommand(int Id)
    : IRequest<Result>;