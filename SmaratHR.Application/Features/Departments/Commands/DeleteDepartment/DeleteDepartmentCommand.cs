using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Departments.Commands.DeleteDepartment;

public record DeleteDepartmentCommand(
    int Id
) : IRequest<Result>;