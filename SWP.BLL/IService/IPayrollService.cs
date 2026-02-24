using SWP.BLL.DTOs.Payroll;

namespace SWP.BLL.IService
{
    public interface IPayrollService
    {
        /// <summary>
        /// Lấy danh sách các kỳ lương có sẵn
        /// </summary>
        List<PayrollPeriodDto> GetAvailablePayrollPeriods();
        
        /// <summary>
        /// Lấy chi tiết phiếu lương của nhân viên theo kỳ lương
        /// </summary>
        PayrollDetailDto GetPayrollDetail(string userId, int periodId);
        
        /// <summary>
        /// Lấy phiếu lương mới nhất của nhân viên
        /// </summary>
        PayrollDetailDto? GetLatestPayroll(string userId);
    }
}
