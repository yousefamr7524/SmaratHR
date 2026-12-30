using SmaratHR.Application.Common.Errors;

namespace SmaratHR.Application.Features.Payrolls.Errors;

public static class PayrollErrors
{
    public static readonly Error EmployeeNotFound =
        new(
            "Payroll.EmployeeNotFound",
            "Employee was not found.");

    public static readonly Error EmployeeSalaryNotFound =
        new(
            "Payroll.EmployeeSalaryNotFound",
            "Employee has no active salary.");

    public static readonly Error PayrollAlreadyGenerated =
        new(
            "Payroll.PayrollAlreadyGenerated",
            "Payroll has already been generated for this month.");

    public static readonly Error PayrollNotFound =
        new(
            "Payroll.PayrollNotFound",
            "Payroll was not found.");

    public static readonly Error PayrollAlreadyApproved =
        new(
            "Payroll.PayrollAlreadyApproved",
            "Payroll has already been approved.");

    public static readonly Error PayrollAlreadyPaid =
        new(
            "Payroll.PayrollAlreadyPaid",
            "Payroll has already been paid.");

    public static readonly Error PayrollNotApproved =
        new(
            "Payroll.PayrollNotApproved",
            "Payroll must be approved before it can be marked as paid.");

    public static readonly Error InvalidPayrollPeriod =
        new(
            "Payroll.InvalidPayrollPeriod",
            "The payroll period is invalid.");

    public static readonly Error NoEmployeesFound =
        new(
            "Payroll.NoEmployeesFound",
            "No employees were found to generate payroll.");

    public static readonly Error PayrollGenerationFailed =
        new(
            "Payroll.PayrollGenerationFailed",
            "Payroll generation failed.");
    public static readonly Error InvalidPayrollStatus =
    new(
        "Payroll.InvalidPayrollStatus",
        "This payroll cannot be processed because its current status is invalid.");
    public static readonly Error NotFound =
    new(
        "Payroll.NotFound",
        "Payroll was not found.");
    public static readonly Error CannotDeletePayroll =
   new(
       "Payroll.CannotDelete",
       "Only payrolls in Draft status can be deleted.");

}