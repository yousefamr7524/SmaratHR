using MediatR;
using SmaratHR.Application.Common.Results;

namespace SmaratHR.Application.Features.WorkShifts.GetWorkShifts;

public sealed record GetWorkShiftsQuery()
    : IRequest<Result<List<WorkShiftResponse>>>;