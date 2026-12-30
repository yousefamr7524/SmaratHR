using MediatR;
using SmaratHR.Application.Common.Models;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.Departments.Commands.CreateDepartment;

public record CreateDepartmentCommand(
    string Name,
    string? Description
) : IRequest<Result<int>>;