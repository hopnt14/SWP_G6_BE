namespace SWP.BLL.DTOs.Payroll
{
    public class PayrollDetailDto
    {
        public int PayrollId { get; set; }
        public string UserId { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Role { get; set; } = null!;
        public string DepartmentName { get; set; } = null!;
        public string PeriodName { get; set; } = null!;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int WorkingDays { get; set; }
        public int TotalDays { get; set; }
        
        // Thu nhập
        public decimal BaseSalary { get; set; }
        public decimal KpiBonus { get; set; }
        public decimal Allowance { get; set; }
        public decimal OvertimeAmount { get; set; }
        public decimal TotalIncome { get; set; }
        
        // Khấu trừ
        public decimal SocialInsurance { get; set; }
        public decimal HealthInsurance { get; set; }
        public decimal PersonalIncomeTax { get; set; }
        public decimal TotalDeduction { get; set; }
        
        // Thực nhận
        public decimal NetSalary { get; set; }
        
        public DateTime? PaidAt { get; set; }
        public List<PayrollItemDto> AdditionalItems { get; set; } = new List<PayrollItemDto>();
    }
}
