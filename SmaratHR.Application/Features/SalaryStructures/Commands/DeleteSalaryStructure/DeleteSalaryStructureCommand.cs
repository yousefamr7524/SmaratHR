using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.SalaryStructures.Commands.DeleteSalaryStructure;

public sealed record DeleteSalaryStructureCommand(
    int Id)
    : IRequest<Result>;