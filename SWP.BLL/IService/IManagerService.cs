using SWP.BLL.DTOs.Manager;

namespace SWP.BLL.IService
{
    public interface IManagerService
    {
        /// <summary>
        /// Get summary statistics for KPI evaluations
        /// </summary>
        Task<EvaluationSummaryDto> GetEvaluationSummaryAsync(string managerId);

        /// <summary>
        /// Get all employees assigned to manager for evaluation in current period
        /// </summary>
        Task<List<EmployeeEvaluationDto>> GetEmployeesToEvaluateAsync(string managerId);

        /// <summary>
        /// Get detailed evaluation information for a specific employee
        /// </summary>
        Task<EmployeeEvaluationDetailDto> GetEmployeeEvaluationDetailAsync(int assignmentId, string managerId);

        /// <summary>
        /// Submit evaluation for an employee
        /// </summary>
        Task<bool> SubmitEvaluationAsync(SubmitEvaluationDto evaluation, string managerId);

        /// <summary>
        /// Get current active evaluation period
        /// </summary>
        Task<int?> GetCurrentEvaluationPeriodAsync();
    }
}
