using Microsoft.EntityFrameworkCore;
using SWP.BLL.DTOs.Manager;
using SWP.BLL.IService;
using SWP.DAL.Models;

namespace SWP.BLL.Service
{
    public class ManagerService : IManagerService
    {
        private readonly HrmSystemContext _context;

        public ManagerService(HrmSystemContext context)
        {
            _context = context;
        }

        public async Task<EvaluationSummaryDto> GetEvaluationSummaryAsync(string managerId)
        {
            var periodId = await GetCurrentEvaluationPeriodAsync();
            if (periodId == null)
            {
                return new EvaluationSummaryDto
                {
                    TotalEmployees = 0,
                    EvaluatedCount = 0,
                    PendingCount = 0,
                    AverageKpi = 0
                };
            }

            var assignments = await _context.EvaluationAssignments
                .Where(ea => ea.ManagerId == managerId && ea.PeriodId == periodId.Value)
                .Include(ea => ea.EvaluationResult)
                .ToListAsync();

            var evaluatedAssignments = assignments.Where(a => a.Status == "Completed").ToList();
            var avgScore = evaluatedAssignments
                .Where(a => a.EvaluationResult != null && a.EvaluationResult.TotalScore.HasValue)
                .Select(a => a.EvaluationResult!.TotalScore!.Value)
                .DefaultIfEmpty(0)
                .Average();

            return new EvaluationSummaryDto
            {
                TotalEmployees = assignments.Count,
                EvaluatedCount = evaluatedAssignments.Count,
                PendingCount = assignments.Count(a => a.Status == "Pending"),
                AverageKpi = Math.Round(avgScore, 2)
            };
        }

        public async Task<List<EmployeeEvaluationDto>> GetEmployeesToEvaluateAsync(string managerId)
        {
            var periodId = await GetCurrentEvaluationPeriodAsync();
            if (periodId == null)
            {
                return new List<EmployeeEvaluationDto>();
            }

            var assignments = await _context.EvaluationAssignments
                .Where(ea => ea.ManagerId == managerId && ea.PeriodId == periodId.Value)
                .Include(ea => ea.Employee)
                    .ThenInclude(e => e.Department)
                .Include(ea => ea.EvaluationResult)
                .Include(ea => ea.Period)
                .ToListAsync();

            var result = new List<EmployeeEvaluationDto>();
            foreach (var assignment in assignments)
            {
                // Get configurations for target score calculation
                var configs = await _context.EvaluationConfigurations
                    .Where(ec => ec.PeriodId == periodId.Value)
                    .ToListAsync();

                var targetScore = configs.Sum(c => c.Weight);

                result.Add(new EmployeeEvaluationDto
                {
                    AssignmentId = assignment.AssignmentId,
                    UserId = assignment.Employee.UserId,
                    FullName = assignment.Employee.FullName ?? "N/A",
                    Position = assignment.Employee.Role,
                    Department = assignment.Employee.Department?.DepartmentName,
                    Status = assignment.Status == "Completed" ? "Evaluated" : "Pending",
                    TargetScore = targetScore,
                    AchievedScore = assignment.EvaluationResult?.TotalScore,
                    Avatar = null
                });
            }

            return result.OrderBy(e => e.Status).ThenBy(e => e.FullName).ToList();
        }

        public async Task<EmployeeEvaluationDetailDto> GetEmployeeEvaluationDetailAsync(int assignmentId, string managerId)
        {
            var assignment = await _context.EvaluationAssignments
                .Where(ea => ea.AssignmentId == assignmentId && ea.ManagerId == managerId)
                .Include(ea => ea.Employee)
                    .ThenInclude(e => e.Department)
                .Include(ea => ea.EvaluationResult)
                .Include(ea => ea.EvaluationDetails)
                    .ThenInclude(ed => ed.Criteria)
                .Include(ea => ea.Period)
                .FirstOrDefaultAsync();

            if (assignment == null)
            {
                throw new Exception("Assignment not found or unauthorized");
            }

            // Get configurations for this period
            var configs = await _context.EvaluationConfigurations
                .Where(ec => ec.PeriodId == assignment.PeriodId)
                .Include(ec => ec.Criteria)
                .ToListAsync();

            var criteriaList = new List<EvaluationCriteriaDto>();
            foreach (var config in configs)
            {
                var existingDetail = assignment.EvaluationDetails
                    .FirstOrDefault(ed => ed.CriteriaId == config.CriteriaId);

                criteriaList.Add(new EvaluationCriteriaDto
                {
                    CriteriaId = config.CriteriaId,
                    CriteriaName = config.Criteria.CriteriaName,
                    Description = config.Criteria.Description,
                    MaxScore = config.Criteria.MaxScore,
                    Weight = config.Weight,
                    Score = existingDetail?.Score,
                    Comment = existingDetail?.Comment,
                    DetailId = existingDetail?.DetailId
                });
            }

            var targetScore = configs.Sum(c => c.Weight);

            return new EmployeeEvaluationDetailDto
            {
                AssignmentId = assignment.AssignmentId,
                UserId = assignment.Employee.UserId,
                FullName = assignment.Employee.FullName ?? "N/A",
                Position = assignment.Employee.Role,
                Department = assignment.Employee.Department?.DepartmentName,
                Status = assignment.Status == "Completed" ? "Evaluated" : "Pending",
                TargetScore = targetScore,
                AchievedScore = assignment.EvaluationResult?.TotalScore,
                Criteria = criteriaList,
                ManagerFeedback = assignment.EvaluationResult?.ManagerFeedback,
                Conclusion = assignment.EvaluationResult?.Conclusion
            };
        }

        public async Task<bool> SubmitEvaluationAsync(SubmitEvaluationDto evaluation, string managerId)
        {
            var assignment = await _context.EvaluationAssignments
                .Where(ea => ea.AssignmentId == evaluation.AssignmentId && ea.ManagerId == managerId)
                .Include(ea => ea.EvaluationDetails)
                .Include(ea => ea.EvaluationResult)
                .FirstOrDefaultAsync();

            if (assignment == null)
            {
                throw new Exception("Assignment not found or unauthorized");
            }

            // Get configurations to validate scores
            var configs = await _context.EvaluationConfigurations
                .Where(ec => ec.PeriodId == assignment.PeriodId)
                .Include(ec => ec.Criteria)
                .ToDictionaryAsync(ec => ec.CriteriaId);

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Update or create evaluation details
                foreach (var scoreDto in evaluation.Scores)
                {
                    if (!configs.ContainsKey(scoreDto.CriteriaId))
                    {
                        throw new Exception($"Invalid criteria ID: {scoreDto.CriteriaId}");
                    }

                    var config = configs[scoreDto.CriteriaId];
                    
                    // Validate score
                    if (scoreDto.Score < 0 || scoreDto.Score > config.Criteria.MaxScore)
                    {
                        throw new Exception($"Score for {config.Criteria.CriteriaName} must be between 0 and {config.Criteria.MaxScore}");
                    }

                    var existingDetail = assignment.EvaluationDetails
                        .FirstOrDefault(ed => ed.CriteriaId == scoreDto.CriteriaId);

                    if (existingDetail != null)
                    {
                        existingDetail.Score = scoreDto.Score;
                        existingDetail.Comment = scoreDto.Comment;
                        existingDetail.UpdatedAt = DateTime.Now;
                    }
                    else
                    {
                        var newDetail = new EvaluationDetail
                        {
                            AssignmentId = assignment.AssignmentId,
                            CriteriaId = scoreDto.CriteriaId,
                            Score = scoreDto.Score,
                            Comment = scoreDto.Comment,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        };
                        _context.EvaluationDetails.Add(newDetail);
                    }
                }

                // Calculate total score (weighted)
                double totalScore = 0;
                foreach (var scoreDto in evaluation.Scores)
                {
                    var config = configs[scoreDto.CriteriaId];
                    var normalizedScore = (scoreDto.Score / config.Criteria.MaxScore) * config.Weight;
                    totalScore += normalizedScore;
                }

                // Check if this is an update (for evaluation history)
                bool isUpdate = assignment.EvaluationResult != null;

                // Update or create evaluation result
                if (assignment.EvaluationResult != null)
                {
                    assignment.EvaluationResult.TotalScore = totalScore;
                    assignment.EvaluationResult.ManagerFeedback = evaluation.ManagerFeedback;
                    assignment.EvaluationResult.Conclusion = evaluation.Conclusion;
                    assignment.EvaluationResult.SubmittedAt = DateTime.Now;
                    assignment.EvaluationResult.UpdatedAt = DateTime.Now;
                }
                else
                {
                    var newResult = new EvaluationResult
                    {
                        AssignmentId = assignment.AssignmentId,
                        TotalScore = totalScore,
                        ManagerFeedback = evaluation.ManagerFeedback,
                        Conclusion = evaluation.Conclusion,
                        SubmittedAt = DateTime.Now,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    };
                    _context.EvaluationResults.Add(newResult);
                }

                // Update assignment status
                assignment.Status = "Completed";
                assignment.UpdatedAt = DateTime.Now;

                // Add evaluation history
                var history = new EvaluationHistory
                {
                    AssignmentId = assignment.AssignmentId,
                    Action = isUpdate ? "Evaluation updated" : "Evaluation submitted",
                    ChangedBy = managerId,
                    OldValue = isUpdate ? assignment.EvaluationResult?.TotalScore.ToString() : null,
                    NewValue = totalScore.ToString("F2"),
                    ChangedAt = DateTime.Now
                };
                _context.EvaluationHistories.Add(history);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<int?> GetCurrentEvaluationPeriodAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            
            var currentPeriod = await _context.EvaluationPeriods
                .Where(p => p.Status == "Active" && p.StartDate <= today && p.EndDate >= today)
                .OrderByDescending(p => p.StartDate)
                .FirstOrDefaultAsync();

            return currentPeriod?.PeriodId;
        }
    }
}
