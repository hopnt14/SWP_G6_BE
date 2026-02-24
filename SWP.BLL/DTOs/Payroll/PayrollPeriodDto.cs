namespace SWP.BLL.DTOs.Payroll
{
    public class PayrollPeriodDto
    {
        public int PeriodId { get; set; }
        public string PeriodName { get; set; } = null!;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string Status { get; set; } = null!;
    }
}
