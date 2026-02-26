namespace SWP.BLL.DTOs.Payroll
{
    public class PaymentConfirmationDto
    {
        public int PayrollId { get; set; }
        public string EmployeeCode { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string DepartmentName { get; set; } = null!;
        public string BankName { get; set; } = null!;
        public string BankAccountNumber { get; set; } = null!;
        public decimal NetSalary { get; set; }
        public string PaymentStatus { get; set; } = "Chờ chi trả"; // "Chờ chi trả" or "Đã chi trả"
        public DateTime? PaidAt { get; set; }
    }
    
    public class PaymentSummaryDto
    {
        public int PendingCount { get; set; }
        public int PaidCount { get; set; }
        public decimal PendingAmount { get; set; }
        public decimal PaidAmount { get; set; }
        
        public List<PaymentConfirmationDto> Payments { get; set; } = new List<PaymentConfirmationDto>();
    }
}
