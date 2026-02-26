namespace SWP.BLL.DTOs.Payroll
{
    public class SalaryCalculationRequestDto
    {
        public string UserId { get; set; } = null!;
        public int PeriodId { get; set; }
    }
}
