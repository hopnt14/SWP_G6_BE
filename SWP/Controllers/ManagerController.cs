using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SWP.BLL.DTOs.Manager;
using SWP.BLL.IService;
using System.Security.Claims;

namespace SWP.Controllers
{
    [ApiController]
    [Route("api/manager")]
    public class ManagerController : ControllerBase
    {
        private readonly IManagerService _managerService;

        public ManagerController(IManagerService managerService)
        {
            _managerService = managerService;
        }

        /// <summary>
        /// Get KPI evaluation summary statistics
        /// </summary>
        [HttpGet("kpi/summary")]
        public async Task<IActionResult> GetEvaluationSummary()
        {
            try
            {
                var managerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(managerId))
                {
                    return Unauthorized(new { message = "User not authenticated" });
                }

                var summary = await _managerService.GetEvaluationSummaryAsync(managerId);
                return Ok(summary);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get all employees to evaluate
        /// </summary>
        [HttpGet("kpi/employees")]
        public async Task<IActionResult> GetEmployeesToEvaluate()
        {
            try
            {
                var managerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(managerId))
                {
                    return Unauthorized(new { message = "User not authenticated" });
                }

                var employees = await _managerService.GetEmployeesToEvaluateAsync(managerId);
                return Ok(employees);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get detailed evaluation information for a specific employee
        /// </summary>
        [HttpGet("kpi/evaluation/{assignmentId}")]
        public async Task<IActionResult> GetEmployeeEvaluationDetail(int assignmentId)
        {
            try
            {
                var managerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(managerId))
                {
                    return Unauthorized(new { message = "User not authenticated" });
                }

                var detail = await _managerService.GetEmployeeEvaluationDetailAsync(assignmentId, managerId);
                return Ok(detail);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("not found") || ex.Message.Contains("unauthorized"))
                {
                    return NotFound(new { message = ex.Message });
                }
                return StatusCode(500, new { message = ex.Message });
            }
        }

        /// <summary>
        /// Submit evaluation for an employee
        /// </summary>
        [HttpPost("kpi/evaluation")]
        public async Task<IActionResult> SubmitEvaluation([FromBody] SubmitEvaluationDto evaluation)
        {
            try
            {
                var managerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(managerId))
                {
                    return Unauthorized(new { message = "User not authenticated" });
                }

                if (evaluation == null || evaluation.Scores == null || !evaluation.Scores.Any())
                {
                    return BadRequest(new { message = "Invalid evaluation data" });
                }

                var result = await _managerService.SubmitEvaluationAsync(evaluation, managerId);
                
                if (result)
                {
                    return Ok(new { message = "Evaluation submitted successfully" });
                }
                else
                {
                    return StatusCode(500, new { message = "Failed to submit evaluation" });
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("not found") || ex.Message.Contains("unauthorized"))
                {
                    return NotFound(new { message = ex.Message });
                }
                if (ex.Message.Contains("Invalid") || ex.Message.Contains("must be between"))
                {
                    return BadRequest(new { message = ex.Message });
                }
                return StatusCode(500, new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get current active evaluation period
        /// </summary>
        [HttpGet("kpi/current-period")]
        public async Task<IActionResult> GetCurrentPeriod()
        {
            try
            {
                var periodId = await _managerService.GetCurrentEvaluationPeriodAsync();
                
                if (periodId == null)
                {
                    return NotFound(new { message = "No active evaluation period found" });
                }

                return Ok(new { periodId = periodId.Value });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
