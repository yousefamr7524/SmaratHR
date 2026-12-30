public class DepartmentSummaryDto
{
    public int TotalDepartments { get; set; }

    public string? LargestDepartment { get; set; }

    public int LargestDepartmentEmployees { get; set; }

    public string? SmallestDepartment { get; set; }

    public int SmallestDepartmentEmployees { get; set; }
}