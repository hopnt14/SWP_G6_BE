namespace SWP.BLL.DTOs.Payroll
{
    public class PayrollItemDto
    {
        public string ItemType { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Amount { get; set; }
    }
}
