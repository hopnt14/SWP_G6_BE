using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SWP.BLL.IService;
using System.Security.Claims;

namespace SWP.Controllers
{
    [ApiController]
    [Route("api/payroll")]
    [Authorize]
    public class PayrollController : ControllerBase
    {
        private readonly IPayrollService _payrollService;

        public PayrollController(IPayrollService payrollService)
        {
            _payrollService = payrollService;
        }

        /// <summary>
        /// Lấy danh sách các kỳ lương có sẵn
        /// </summary>
        [HttpGet("periods")]
        public IActionResult GetPayrollPeriods()
        {
            try
            {
                var periods = _payrollService.GetAvailablePayrollPeriods();
                return Ok(periods);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Lấy chi tiết phiếu lương theo kỳ
        /// </summary>
        [HttpGet("detail")]
        public IActionResult GetPayrollDetail([FromQuery] int periodId)
        {
            try
            {
                var userId = GetCurrentUserId();
                var payroll = _payrollService.GetPayrollDetail(userId, periodId);
                return Ok(payroll);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Lấy phiếu lương mới nhất
        /// </summary>
        [HttpGet("latest")]
        public IActionResult GetLatestPayroll()
        {
            try
            {
                var userId = GetCurrentUserId();
                var payroll = _payrollService.GetLatestPayroll(userId);
                
                if (payroll == null)
                {
                    return NotFound(new { message = "Chưa có phiếu lương nào" });
                }
                
                return Ok(payroll);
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
