using SWP.BLL.DTOs.HR;

namespace SWP.BLL.IService
{
    public interface IHRService
    {
        // Benefit Policy Management
        Task<List<BenefitPolicyDto>> GetAllBenefitPoliciesAsync();
        Task<BenefitPolicyDto?> GetBenefitPolicyByIdAsync(int id);
        Task<BenefitPolicyDto> CreateBenefitPolicyAsync(CreateBenefitPolicyDto dto);
        Task<BenefitPolicyDto?> UpdateBenefitPolicyAsync(UpdateBenefitPolicyDto dto);
        Task<bool> DeleteBenefitPolicyAsync(int id);
        Task<BenefitPolicySummaryDto> GetBenefitPolicySummaryAsync();

        // Salary Policy Management
        Task<List<SalaryPolicyDto>> GetAllSalaryPoliciesAsync();
        Task<SalaryPolicyDto?> GetSalaryPolicyByIdAsync(int id);
        Task<SalaryPolicyDto> CreateSalaryPolicyAsync(CreateSalaryPolicyDto dto);
        Task<SalaryPolicyDto?> UpdateSalaryPolicyAsync(UpdateSalaryPolicyDto dto);
        Task<bool> DeleteSalaryPolicyAsync(int id);

        // Employee Salary Assignment
        Task<List<EmployeeSalaryDto>> GetAllEmployeesWithSalaryAsync();
        Task<EmployeeSalaryDto?> GetEmployeeSalaryByIdAsync(string userId);
        Task<EmployeeSalaryDto> AssignSalaryToEmployeeAsync(AssignSalaryDto dto);
        Task<EmployeeSalaryDto?> UpdateEmployeeSalaryAsync(UpdateEmployeeSalaryDto dto);
        Task<SalaryAssignmentSummaryDto> GetSalaryAssignmentSummaryAsync();
        
        // Dashboard
        Task<HRDashboardSummaryDto> GetDashboardSummaryAsync();
    }
}
