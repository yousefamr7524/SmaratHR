using MediatR;
using SmaratHR.Application.Common.Results;
using SmaratHR.Application.Features.WorkShifts.GetWorkShifts;

namespace SmaratHR.Application.Features.WorkShifts.GetWorkShiftById;

public sealed record GetWorkShiftByIdQuery(
    int Id)
    : IRequest<Result<WorkShiftResponse>>;