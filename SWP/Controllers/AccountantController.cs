using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SWP.BLL.DTOs.Payroll;
using SWP.BLL.IService;
using System.Security.Claims;

namespace SWP.Controllers
{
    [ApiController]
    [Route("api/accountant")]
    [Authorize(Roles = "Accountant")]
    public class AccountantController : ControllerBase
    {
        private readonly IAccountantService _accountantService;

        public AccountantController(IAccountantService accountantService)
        {
            _accountantService = accountantService;
        }

        /// <summary>
        /// Lấy danh sách nhân viên và dữ liệu đầu vào để tính lương
        /// GET /api/accountant/salary-inputs?periodId=1&department=IT
        /// </summary>
        [HttpGet("salary-inputs")]
        public IActionResult GetSalaryInputs([FromQuery] int periodId, [FromQuery] string? department = null)
        {
            try
            {
                var result = _accountantService.GetSalaryInputs(periodId, department);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Tính lương cho một nhân viên
        /// POST /api/accountant/calculate-salary
        /// Body: { "userId": "EMP001", "periodId": 1 }
        /// </summary>
        [HttpPost("calculate-salary")]
        public IActionResult CalculateSalary([FromBody] SalaryCalculationRequestDto request)
        {
            try
            {
                var accountantId = GetCurrentUserId();
                var result = _accountantService.CalculateSalary(request, accountantId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Tính lương cho tất cả nhân viên trong kỳ
        /// POST /api/accountant/calculate-all?periodId=1
        /// </summary>
        [HttpPost("calculate-all")]
        public IActionResult CalculateAllSalaries([FromQuery] int periodId)
        {
            try
            {
                var accountantId = GetCurrentUserId();
                _accountantService.CalculateAllSalaries(periodId, accountantId);
                return Ok(new { message = "Đã tính lương cho tất cả nhân viên" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Lấy tổng hợp bảng lương theo kỳ
        /// GET /api/accountant/payroll-summary?periodId=1&department=IT
        /// </summary>
        [HttpGet("payroll-summary")]
        public IActionResult GetPayrollSummary([FromQuery] int periodId, [FromQuery] string? department = null)
        {
            try
            {
                var result = _accountantService.GetPayrollSummary(periodId, department);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Xuất dữ liệu bảng lương
        /// GET /api/accountant/export-payroll?periodId=1&format=excel
        /// </summary>
        [HttpGet("export-payroll")]
        public IActionResult ExportPayroll([FromQuery] int periodId, [FromQuery] string format = "excel")
        {
            try
            {
                var data = _accountantService.ExportPayroll(periodId, format);
                
                // Return CSV for now (Excel and PDF require additional packages)
                return File(data, "text/csv; charset=utf-8", $"BangLuong_{periodId}.csv");
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Lấy danh sách chi trả lương
        /// GET /api/accountant/payment-summary?periodId=1&status=Chờ chi trả
        /// </summary>
        [HttpGet("payment-summary")]
        public IActionResult GetPaymentSummary([FromQuery] int periodId, [FromQuery] string? status = null)
        {
            try
            {
                var result = _accountantService.GetPaymentSummary(periodId, status);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Xác nhận chi trả lương cho một nhân viên
        /// POST /api/accountant/confirm-payment/123
        /// </summary>
        [HttpPost("confirm-payment/{payrollId}")]
        public IActionResult ConfirmPayment(int payrollId)
        {
            try
            {
                _accountantService.ConfirmPayment(payrollId);
                return Ok(new { message = "Đã xác nhận chi trả" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Xác nhận chi trả tất cả
        /// POST /api/accountant/confirm-all?periodId=1
        /// </summary>
        [HttpPost("confirm-all")]
        public IActionResult ConfirmAllPayments([FromQuery] int periodId)
        {
            try
            {
                _accountantService.ConfirmAllPayments(periodId);
                return Ok(new { message = "Đã xác nhận chi trả tất cả" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Xuất file ngân hàng
        /// GET /api/accountant/export-bank-file?periodId=1
        /// </summary>
        [HttpGet("export-bank-file")]
        public IActionResult ExportBankFile([FromQuery] int periodId)
        {
            try
            {
                var data = _accountantService.ExportBankFile(periodId);
                return File(data, "text/csv; charset=utf-8", $"ChiTraLuong_{periodId}.csv");
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        private string GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)
                           ?? User.FindFirst("userId")
                           ?? User.FindFirst("sub");

            if (userIdClaim == null)
            {
                throw new UnauthorizedAccessException("Không tìm thấy thông tin người dùng");
            }

            return userIdClaim.Value;
        }
    }
}
