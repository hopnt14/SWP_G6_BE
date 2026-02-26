namespace SWP.BLL.DTOs.HR
{
    public class HRDashboardSummaryDto
    {
        public int TotalEmployees { get; set; }
        public decimal TotalMonthlySalary { get; set; }
        public int TotalBenefitPolicies { get; set; }
        public int TotalSalaryLevels { get; set; }
        
        public List<DepartmentSalaryDto> DepartmentSalaries { get; set; } = new List<DepartmentSalaryDto>();
        public List<RecentActivityDto> RecentActivities { get; set; } = new List<RecentActivityDto>();
    }
    
    public class DepartmentSalaryDto
    {
        public string DepartmentName { get; set; } = null!;
        public int EmployeeCount { get; set; }
        public decimal TotalSalary { get; set; }
        public decimal Percentage { get; set; }
    }
    
    public class RecentActivityDto
    {
        public string ActivityText { get; set; } = null!;
        public DateTime ActivityTime { get; set; }
        public string ActivityType { get; set; } = null!; // "salary", "benefit", "assignment"
    }
}
