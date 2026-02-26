namespace SWP.BLL.DTOs.HR
{
    public class SalaryPolicyDto
    {
        public int PolicyId { get; set; }
        public string RoleId { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty; // Junior, Middle, Senior, etc.
        public decimal? BaseSalary { get; set; }
        public decimal? OTRate { get; set; }
        public decimal? PenaltyRate { get; set; }
        public DateOnly? EffectiveFrom { get; set; }
    }

    public class CreateSalaryPolicyDto
    {
        public string RoleId { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
        public decimal BaseSalary { get; set; }
        public decimal OTRate { get; set; }
        public decimal PenaltyRate { get; set; }
        public DateOnly? EffectiveFrom { get; set; }
    }

    public class UpdateSalaryPolicyDto
    {
        public int PolicyId { get; set; }
        public decimal? BaseSalary { get; set; }
        public decimal? OTRate { get; set; }
        public decimal? PenaltyRate { get; set; }
    }
}
