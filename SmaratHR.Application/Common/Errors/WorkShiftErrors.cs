using SmaratHR.Application.Common.Errors;

namespace SmaratHR.Application.Features.WorkShifts.Errors;

public static class WorkShiftErrors
{
    public static readonly Error WorkShiftNotFound =
        new(
            "WorkShift.NotFound",
            "Work shift was not found.");

    public static readonly Error WorkShiftAlreadyExists =
        new(
            "WorkShift.AlreadyExists",
            "Work shift already exists.");

    public static readonly Error WorkShiftInUse =
        new(
            "WorkShift.InUse",
            "Work shift is assigned to employees and cannot be deleted.");
    public static readonly Error WorkShiftTimeAlreadyExists =
    new(
        "WorkShift.TimeAlreadyExists",
        "A work shift with the same start and end time already exists.");
}