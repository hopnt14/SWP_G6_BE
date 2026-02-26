using SWP.BLL.DTOs.Payroll;

namespace SWP.BLL.IService
{
    public interface IAccountantService
    {
        /// <summary>
        /// Lấy danh sách nhân viên và dữ liệu đầu vào để tính lương
        /// </summary>
        List<SalaryInputDto> GetSalaryInputs(int periodId, string? departmentFilter = null);
        
        /// <summary>
        /// Tính lương cho một nhân viên
        /// </summary>
        PayrollDetailDto CalculateSalary(SalaryCalculationRequestDto request, string accountantId);
        
        /// <summary>
        /// Tính lương cho tất cả nhân viên trong kỳ
        /// </summary>
        void CalculateAllSalaries(int periodId, string accountantId);
        
        /// <summary>
        /// Lấy tổng hợp bảng lương theo kỳ
        /// </summary>
        PayrollSummaryDto GetPayrollSummary(int periodId, string? departmentFilter = null);
        
        /// <summary>
        /// Xuất dữ liệu bảng lương (chuẩn bị cho Excel/PDF)
        /// </summary>
        byte[] ExportPayroll(int periodId, string format); // format: "excel" or "pdf"
        
        /// <summary>
        /// Lấy danh sách chi trả lương
        /// </summary>
        PaymentSummaryDto GetPaymentSummary(int periodId, string? statusFilter = null);
        
        /// <summary>
        /// Xác nhận chi trả lương cho một nhân viên
        /// </summary>
        void ConfirmPayment(int payrollId);
        
        /// <summary>
        /// Xác nhận chi trả tất cả
        /// </summary>
        void ConfirmAllPayments(int periodId);
        
        /// <summary>
        /// Xuất file ngân hàng
        /// </summary>
        byte[] ExportBankFile(int periodId);
    }
}
