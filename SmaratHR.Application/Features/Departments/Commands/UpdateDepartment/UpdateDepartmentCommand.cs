using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Departments.Commands.UpdateDepartment;

public record UpdateDepartmentCommand(
    int Id,
    string Name,
    string? Description
) : IRequest<Result>;