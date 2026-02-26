using Microsoft.AspNetCore.Mvc;
using SWP.BLL.DTOs.HR;
using SWP.BLL.IService;

namespace SWP.Controllers
{
    [ApiController]
    [Route("api/hr")]
    public class HRController : ControllerBase
    {
        private readonly IHRService _hrService;

        public HRController(IHRService hrService)
        {
            _hrService = hrService;
        }

        #region Benefit Policy Endpoints

        [HttpGet("benefit-policies")]
        public async Task<IActionResult> GetAllBenefitPolicies()
        {
            try
            {
                var policies = await _hrService.GetAllBenefitPoliciesAsync();
                return Ok(policies);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("benefit-policies/{id}")]
        public async Task<IActionResult> GetBenefitPolicyById(int id)
        {
            try
            {
                var policy = await _hrService.GetBenefitPolicyByIdAsync(id);
                if (policy == null)
                    return NotFound(new { message = "Benefit policy not found" });

                return Ok(policy);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost("benefit-policies")]
        public async Task<IActionResult> CreateBenefitPolicy([FromBody] CreateBenefitPolicyDto dto)
        {
            try
            {
                var policy = await _hrService.CreateBenefitPolicyAsync(dto);
                return CreatedAtAction(nameof(GetBenefitPolicyById), new { id = policy.BenefitAssignmentId }, policy);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPut("benefit-policies")]
        public async Task<IActionResult> UpdateBenefitPolicy([FromBody] UpdateBenefitPolicyDto dto)
        {
            try
            {
                var policy = await _hrService.UpdateBenefitPolicyAsync(dto);
                if (policy == null)
                    return NotFound(new { message = "Benefit policy not found" });

                return Ok(policy);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpDelete("benefit-policies/{id}")]
        public async Task<IActionResult> DeleteBenefitPolicy(int id)
        {
            try
            {
                var result = await _hrService.DeleteBenefitPolicyAsync(id);
                if (!result)
                    return NotFound(new { message = "Benefit policy not found" });

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("benefit-policies/summary")]
        public async Task<IActionResult> GetBenefitPolicySummary()
        {
            try
            {
                var summary = await _hrService.GetBenefitPolicySummaryAsync();
                return Ok(summary);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        #endregion

        #region Salary Policy Endpoints

        [HttpGet("salary-policies")]
        public async Task<IActionResult> GetAllSalaryPolicies()
        {
            try
            {
                var policies = await _hrService.GetAllSalaryPoliciesAsync();
                return Ok(policies);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("salary-policies/{id}")]
        public async Task<IActionResult> GetSalaryPolicyById(int id)
        {
            try
            {
                var policy = await _hrService.GetSalaryPolicyByIdAsync(id);
                if (policy == null)
                    return NotFound(new { message = "Salary policy not found" });

                return Ok(policy);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost("salary-policies")]
        public async Task<IActionResult> CreateSalaryPolicy([FromBody] CreateSalaryPolicyDto dto)
        {
            try
            {
                var policy = await _hrService.CreateSalaryPolicyAsync(dto);
                return CreatedAtAction(nameof(GetSalaryPolicyById), new { id = policy.PolicyId }, policy);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPut("salary-policies")]
        public async Task<IActionResult> UpdateSalaryPolicy([FromBody] UpdateSalaryPolicyDto dto)
        {
            try
            {
                var policy = await _hrService.UpdateSalaryPolicyAsync(dto);
                if (policy == null)
                    return NotFound(new { message = "Salary policy not found" });

                return Ok(policy);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpDelete("salary-policies/{id}")]
        public async Task<IActionResult> DeleteSalaryPolicy(int id)
        {
            try
            {
                var result = await _hrService.DeleteSalaryPolicyAsync(id);
                if (!result)
                    return NotFound(new { message = "Salary policy not found" });

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        #endregion

        #region Employee Salary Assignment Endpoints

        [HttpGet("employees/salary")]
        public async Task<IActionResult> GetAllEmployeesWithSalary()
        {
            try
            {
                var employees = await _hrService.GetAllEmployeesWithSalaryAsync();
                return Ok(employees);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("employees/{userId}/salary")]
        public async Task<IActionResult> GetEmployeeSalaryById(string userId)
        {
            try
            {
                var employee = await _hrService.GetEmployeeSalaryByIdAsync(userId);
                if (employee == null)
                    return NotFound(new { message = "Employee not found" });

                return Ok(employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost("employees/salary")]
        public async Task<IActionResult> AssignSalaryToEmployee([FromBody] AssignSalaryDto dto)
        {
            try
            {
                var employee = await _hrService.AssignSalaryToEmployeeAsync(dto);
                return Ok(employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPut("employees/salary")]
        public async Task<IActionResult> UpdateEmployeeSalary([FromBody] UpdateEmployeeSalaryDto dto)
        {
            try
            {
                var employee = await _hrService.UpdateEmployeeSalaryAsync(dto);
                if (employee == null)
                    return NotFound(new { message = "Contract not found" });

                return Ok(employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("employees/salary/summary")]
        public async Task<IActionResult> GetSalaryAssignmentSummary()
        {
            try
            {
                var summary = await _hrService.GetSalaryAssignmentSummaryAsync();
                return Ok(summary);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        #endregion

        #region Dashboard Endpoints

        [HttpGet("dashboard/summary")]
        public async Task<IActionResult> GetDashboardSummary()
        {
            try
            {
                var summary = await _hrService.GetDashboardSummaryAsync();
                return Ok(summary);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        #endregion
    }
}
