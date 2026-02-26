namespace SWP.BLL.DTOs.Payroll
{
    public class SalaryInputDto
    {
        public string UserId { get; set; } = null!;
        public string EmployeeCode { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Position { get; set; } = null!;
        public string DepartmentName { get; set; } = null!;
        
        // Input data
        public decimal BaseSalary { get; set; }
        public int WorkingDays { get; set; }
        public int TotalDays { get; set; }
        public decimal OvertimeHours { get; set; }
        public decimal OvertimeMultiplier { get; set; }
        public decimal KpiScore { get; set; }
        
        // Status
        public bool IsCalculated { get; set; }
        public string Status { get; set; } = "Chờ tính"; // "Chờ tính" or "Đã tính"
    }
}
