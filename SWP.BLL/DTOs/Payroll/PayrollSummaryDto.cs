namespace SWP.BLL.DTOs.Payroll
{
    public class PayrollSummaryDto
    {
        public int TotalEmployees { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal TotalDeduction { get; set; }
        public decimal TotalNetSalary { get; set; }
        
        public List<PayrollDetailDto> Payrolls { get; set; } = new List<PayrollDetailDto>();
    }
}
