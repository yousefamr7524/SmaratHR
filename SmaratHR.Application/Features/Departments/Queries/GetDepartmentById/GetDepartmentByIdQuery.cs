using MediatR;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Departments.DTOs;

namespace SmaratHR.Application.Features.Departments.Queries.GetDepartmentById;

public record GetDepartmentByIdQuery(
    int Id
) : IRequest<Result<DepartmentDto>>;