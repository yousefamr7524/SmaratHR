namespace SmaratHR.Application.Features.WorkShifts.GetWorkShifts;

public sealed record WorkShiftResponse(
    int Id,
    string Name,
    TimeOnly StartTime,
    TimeOnly EndTime,
    int GracePeriodMinutes,
    bool IsActive);