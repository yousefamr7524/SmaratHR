using SmaratHR.Domain.Common;
using SmaratHR.Domain.Entity;
using SmaratHR.Domain.Enums;

namespace SmaratHR.Domain.Entities;

public class Employee : BaseEntity
{
    public string EmployeeCode { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string MobileNumber { get; set; } = null!;


    public DateTime? DateOfBirth { get; set; }

    public Gender? Gender { get; set; }

    public MaritalStatus? MaritalStatus { get; set; }

    public string? Nationality { get; set; }


    

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? ZipCode { get; set; }


    public string? ProfilePhoto { get; set; }


    

    public EmployeeType EmployeeType { get; set; }

    public DateTime JoiningDate { get; set; }

    public string? OfficeLocation { get; set; }


    

    public int DepartmentId { get; set; }

    public Department Department { get; set; } = null!;


    
    public int PositionId { get; set; }

    public Position Position { get; set; } = null!;


    
    public int? ManagerId { get; set; }

    public Employee? Manager { get; set; }

    public ICollection<Employee> TeamMembers { get; set; }
        = new List<Employee>();
    public ICollection<LeaveBalance> LeaveBalances { get; set; }
    = new List<LeaveBalance>();

    public ICollection<LeaveRequest> LeaveRequests { get; set; }
        = new List<LeaveRequest>();

    public ICollection<LeaveRequest> ApprovedLeaveRequests { get; set; }
        = new List<LeaveRequest>();
    public ICollection<Attendance> Attendances { get; set; }
    = new List<Attendance>();
    public ICollection<Payroll> Payrolls { get; set; }
    = new List<Payroll>();
    public int WorkShiftId { get; set; }
    public WorkShift WorkShift { get; set; } = null!;


    public string ApplicationUserId { get; set; } = null!;

    public EmployeeStatus Status { get; set; }

    public bool IsDeleted { get; set; }
}