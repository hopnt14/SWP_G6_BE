namespace SWP.BLL.DTOs.HR
{
    public class EmployeeSalaryDto
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
        public decimal? BaseSalary { get; set; }
        public string Status { get; set; } = string.Empty; // Đã gán, Chờ gán lương
        public int? ContractId { get; set; }
        public string? ContractType { get; set; }
        public string? SalaryType { get; set; }
    }

    public class AssignSalaryDto
    {
        public string UserId { get; set; } = string.Empty;
        public decimal BaseSalary { get; set; }
        public string SalaryType { get; set; } = "Monthly"; // Monthly, Hourly
        public string ContractType { get; set; } = "Full-time";
        public DateOnly StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
    }

    public class UpdateEmployeeSalaryDto
    {
        public int ContractId { get; set; }
        public decimal? BaseSalary { get; set; }
        public string? SalaryType { get; set; }
        public string? ContractType { get; set; }
    }

    public class SalaryAssignmentSummaryDto
    {
        public int AssignedEmployees { get; set; }
        public int UnassignedEmployees { get; set; }
        public decimal TotalMonthlySalary { get; set; }
    }
}
