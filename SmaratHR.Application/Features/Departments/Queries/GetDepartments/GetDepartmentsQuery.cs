using MediatR;
using SmaratHR.Application.Common.Models;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.Departments.DTOs;

namespace SmaratHR.Application.Features.Departments.Queries.GetDepartments;

public record GetDepartmentsQuery
    : IRequest<Result<List<DepartmentDto>>>;