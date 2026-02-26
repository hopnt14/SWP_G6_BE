namespace SWP.BLL.DTOs.HR
{
    public class BenefitPolicyDto
    {
        public int BenefitAssignmentId { get; set; }
        public string? UserId { get; set; }
        public string BenefitName { get; set; } = string.Empty;
        public string BenefitType { get; set; } = string.Empty; // Bảo hiểm, Phụ cấp, Thưởng, Phúc lợi
        public decimal? Amount { get; set; }
        public decimal? Percentage { get; set; } // For insurance percentage
        public string Formula { get; set; } = string.Empty; // e.g., "Lương cơ bản x 9%"
        public string ApplicableTo { get; set; } = string.Empty; // e.g., "Tất cả nhân viên chính thức"
        public DateOnly? EffectiveFrom { get; set; }
        public string Status { get; set; } = "Đang áp dụng"; // Đang áp dụng, Tạm dừng
        public string Description { get; set; } = string.Empty;
    }

    public class CreateBenefitPolicyDto
    {
        public string BenefitName { get; set; } = string.Empty;
        public string BenefitType { get; set; } = string.Empty;
        public decimal? Amount { get; set; }
        public decimal? Percentage { get; set; }
        public string Formula { get; set; } = string.Empty;
        public string ApplicableTo { get; set; } = string.Empty;
        public DateOnly? EffectiveFrom { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class UpdateBenefitPolicyDto
    {
        public int BenefitAssignmentId { get; set; }
        public string? BenefitName { get; set; }
        public string? BenefitType { get; set; }
        public decimal? Amount { get; set; }
        public decimal? Percentage { get; set; }
        public string? Formula { get; set; }
        public string? ApplicableTo { get; set; }
        public string? Status { get; set; }
        public string? Description { get; set; }
    }

    public class BenefitPolicySummaryDto
    {
        public int TotalInsurance { get; set; }
        public int TotalAllowance { get; set; }
        public int TotalBonus { get; set; }
        public int TotalBenefits { get; set; }
    }
}
