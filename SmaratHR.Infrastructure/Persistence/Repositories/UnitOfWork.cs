using SmaratHR.Application.Common.Interfaces;

namespace SmaratHR.Infrastructure.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public IDepartmentRepository Departments { get; }

    public IPositionRepository Positions { get; }

    public IEmployeeRepository Employees { get; }

    public ILeaveTypeRepository LeaveTypes { get; }

    public ILeaveBalanceRepository LeaveBalances { get; }

    public ILeaveRequestRepository LeaveRequests { get; }

    public IPublicHolidayRepository PublicHolidays { get; }
    public IAttendanceRepository Attendances { get; }
    public IEmployeeSalaryRepository EmployeeSalaries { get; }
    public ISalaryStructureRepository SalaryStructures { get; }
    public IPayrollRepository Payrolls { get; }
    public IWorkShiftRepository WorkShifts { get; }

    public IAuditLogRepository AuditLogs { get; }

    public UnitOfWork(
        ApplicationDbContext context,
        IDepartmentRepository departmentRepository,
        IPositionRepository positionRepository,
        IEmployeeRepository employeeRepository,
        ILeaveTypeRepository leaveTypeRepository,
        ILeaveBalanceRepository leaveBalanceRepository,
        ILeaveRequestRepository leaveRequestRepository,
        IPublicHolidayRepository publicHolidayRepository,
        IAttendanceRepository attendances,
        IEmployeeSalaryRepository employeeSalaries,
        ISalaryStructureRepository salaryStructures,
        IPayrollRepository payrolls,
        IWorkShiftRepository workShifts,
        IAuditLogRepository auditLogs)
    {
        _context = context;

        Departments = departmentRepository;
        Positions = positionRepository;
        Employees = employeeRepository;
        LeaveTypes = leaveTypeRepository;
        LeaveBalances = leaveBalanceRepository;
        LeaveRequests = leaveRequestRepository;
        PublicHolidays = publicHolidayRepository;
        Attendances = attendances;
        EmployeeSalaries = employeeSalaries;
        SalaryStructures = salaryStructures;
        Payrolls = payrolls;
        WorkShifts = workShifts;
        AuditLogs = auditLogs;
    }

    public async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}