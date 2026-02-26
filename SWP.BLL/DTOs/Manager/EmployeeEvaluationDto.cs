namespace SWP.BLL.DTOs.Manager
{
    public class EmployeeEvaluationDto
    {
        public string UserId { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string? Position { get; set; }
        public string? Department { get; set; }
        public string Status { get; set; } = null!; // "Pending", "Evaluated"
        public int AssignmentId { get; set; }
        public double? TargetScore { get; set; }
        public double? AchievedScore { get; set; }
        public string? Avatar { get; set; }
    }

    public class EmployeeEvaluationDetailDto
    {
        public int AssignmentId { get; set; }
        public string UserId { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string? Position { get; set; }
        public string? Department { get; set; }
        public string Status { get; set; } = null!;
        public double? TargetScore { get; set; }
        public double? AchievedScore { get; set; }
        public List<EvaluationCriteriaDto> Criteria { get; set; } = new List<EvaluationCriteriaDto>();
        public string? ManagerFeedback { get; set; }
        public string? Conclusion { get; set; }
    }

    public class EvaluationCriteriaDto
    {
        public int CriteriaId { get; set; }
        public string CriteriaName { get; set; } = null!;
        public string? Description { get; set; }
        public double MaxScore { get; set; }
        public double Weight { get; set; } // Weight percentage (0-100)
        public double? Score { get; set; }
        public string? Comment { get; set; }
        public int? DetailId { get; set; }
    }

    public class SubmitEvaluationDto
    {
        public int AssignmentId { get; set; }
        public List<CriteriaScoreDto> Scores { get; set; } = new List<CriteriaScoreDto>();
        public string? ManagerFeedback { get; set; }
        public string? Conclusion { get; set; }
    }

    public class CriteriaScoreDto
    {
        public int CriteriaId { get; set; }
        public double Score { get; set; }
        public string? Comment { get; set; }
    }

    public class EvaluationSummaryDto
    {
        public int TotalEmployees { get; set; }
        public int EvaluatedCount { get; set; }
        public int PendingCount { get; set; }
        public double AverageKpi { get; set; }
    }
}
