using Microsoft.EntityFrameworkCore;
using SWP.BLL.DTOs.HR;
using SWP.BLL.IService;
using SWP.DAL.Models;

namespace SWP.BLL.Service
{
    public class HRService : IHRService
    {
        private readonly HrmSystemContext _context;

        public HRService(HrmSystemContext context)
        {
            _context = context;
        }

        #region Benefit Policy Management

        public async Task<List<BenefitPolicyDto>> GetAllBenefitPoliciesAsync()
        {
            var policies = await _context.BenefitAssignments
                .Where(b => b.UserId == null) // Global policies (not assigned to specific user)
                .Select(b => new BenefitPolicyDto
                {
                    BenefitAssignmentId = b.BenefitAssignmentId,
                    BenefitName = b.BenefitName ?? "",
                    BenefitType = b.BenefitType ?? "",
                    Amount = b.Amount,
                    EffectiveFrom = b.EffectiveFrom,
                    Status = "Đang áp dụng"
                })
                .ToListAsync();

            return policies;
        }

        public async Task<BenefitPolicyDto?> GetBenefitPolicyByIdAsync(int id)
        {
            var policy = await _context.BenefitAssignments
                .Where(b => b.BenefitAssignmentId == id)
                .Select(b => new BenefitPolicyDto
                {
                    BenefitAssignmentId = b.BenefitAssignmentId,
                    BenefitName = b.BenefitName ?? "",
                    BenefitType = b.BenefitType ?? "",
                    Amount = b.Amount,
                    EffectiveFrom = b.EffectiveFrom,
                    Status = "Đang áp dụng"
                })
                .FirstOrDefaultAsync();

            return policy;
        }

        public async Task<BenefitPolicyDto> CreateBenefitPolicyAsync(CreateBenefitPolicyDto dto)
        {
            var benefit = new BenefitAssignment
            {
                UserId = null, // Global policy
                BenefitName = dto.BenefitName,
                BenefitType = dto.BenefitType,
                Amount = dto.Amount ?? dto.Percentage,
                EffectiveFrom = dto.EffectiveFrom ?? DateOnly.FromDateTime(DateTime.Now)
            };

            _context.BenefitAssignments.Add(benefit);
            await _context.SaveChangesAsync();

            return new BenefitPolicyDto
            {
                BenefitAssignmentId = benefit.BenefitAssignmentId,
                BenefitName = benefit.BenefitName ?? "",
                BenefitType = benefit.BenefitType ?? "",
                Amount = benefit.Amount,
                EffectiveFrom = benefit.EffectiveFrom,
                Status = "Đang áp dụng"
            };
        }

        public async Task<BenefitPolicyDto?> UpdateBenefitPolicyAsync(UpdateBenefitPolicyDto dto)
        {
            var benefit = await _context.BenefitAssignments.FindAsync(dto.BenefitAssignmentId);
            if (benefit == null) return null;

            if (dto.BenefitName != null) benefit.BenefitName = dto.BenefitName;
            if (dto.BenefitType != null) benefit.BenefitType = dto.BenefitType;
            if (dto.Amount.HasValue) benefit.Amount = dto.Amount;
            if (dto.Percentage.HasValue) benefit.Amount = dto.Percentage;

            await _context.SaveChangesAsync();

            return await GetBenefitPolicyByIdAsync(dto.BenefitAssignmentId);
        }

        public async Task<bool> DeleteBenefitPolicyAsync(int id)
        {
            var benefit = await _context.BenefitAssignments.FindAsync(id);
            if (benefit == null) return false;

            _context.BenefitAssignments.Remove(benefit);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<BenefitPolicySummaryDto> GetBenefitPolicySummaryAsync()
        {
            var policies = await _context.BenefitAssignments
                .Where(b => b.UserId == null)
                .ToListAsync();

            return new BenefitPolicySummaryDto
            {
                TotalInsurance = policies.Count(p => p.BenefitType == "Bảo hiểm"),
                TotalAllowance = policies.Count(p => p.BenefitType == "Phụ cấp"),
                TotalBonus = policies.Count(p => p.BenefitType == "Thưởng"),
                TotalBenefits = policies.Count(p => p.BenefitType == "Phúc lợi")
            };
        }

        #endregion

        #region Salary Policy Management

        public async Task<List<SalaryPolicyDto>> GetAllSalaryPoliciesAsync()
        {
            var policies = await _context.SalaryPolicies
                .Select(s => new SalaryPolicyDto
                {
                    PolicyId = s.PolicyId,
                    RoleId = s.RoleId ?? "",
                    BaseSalary = s.BaseSalary,
                    OTRate = s.Otrate,
                    PenaltyRate = s.PenaltyRate,
                    EffectiveFrom = s.EffectiveFrom
                })
                .ToListAsync();

            return policies;
        }

        public async Task<SalaryPolicyDto?> GetSalaryPolicyByIdAsync(int id)
        {
            var policy = await _context.SalaryPolicies
                .Where(s => s.PolicyId == id)
                .Select(s => new SalaryPolicyDto
                {
                    PolicyId = s.PolicyId,
                    RoleId = s.RoleId ?? "",
                    BaseSalary = s.BaseSalary,
                    OTRate = s.Otrate,
                    PenaltyRate = s.PenaltyRate,
                    EffectiveFrom = s.EffectiveFrom
                })
                .FirstOrDefaultAsync();

            return policy;
        }

        public async Task<SalaryPolicyDto> CreateSalaryPolicyAsync(CreateSalaryPolicyDto dto)
        {
            var policy = new SalaryPolicy
            {
                RoleId = dto.RoleId,
                BaseSalary = dto.BaseSalary,
                Otrate = dto.OTRate,
                PenaltyRate = dto.PenaltyRate,
                EffectiveFrom = dto.EffectiveFrom ?? DateOnly.FromDateTime(DateTime.Now)
            };

            _context.SalaryPolicies.Add(policy);
            await _context.SaveChangesAsync();

            return new SalaryPolicyDto
            {
                PolicyId = policy.PolicyId,
                RoleId = policy.RoleId ?? "",
                BaseSalary = policy.BaseSalary,
                OTRate = policy.Otrate,
                PenaltyRate = policy.PenaltyRate,
                EffectiveFrom = policy.EffectiveFrom
            };
        }

        public async Task<SalaryPolicyDto?> UpdateSalaryPolicyAsync(UpdateSalaryPolicyDto dto)
        {
            var policy = await _context.SalaryPolicies.FindAsync(dto.PolicyId);
            if (policy == null) return null;

            if (dto.BaseSalary.HasValue) policy.BaseSalary = dto.BaseSalary;
            if (dto.OTRate.HasValue) policy.Otrate = dto.OTRate;
            if (dto.PenaltyRate.HasValue) policy.PenaltyRate = dto.PenaltyRate;

            await _context.SaveChangesAsync();

            return await GetSalaryPolicyByIdAsync(dto.PolicyId);
        }

        public async Task<bool> DeleteSalaryPolicyAsync(int id)
        {
            var policy = await _context.SalaryPolicies.FindAsync(id);
            if (policy == null) return false;

            _context.SalaryPolicies.Remove(policy);
            await _context.SaveChangesAsync();
            return true;
        }

        #endregion

        #region Employee Salary Assignment

        public async Task<List<EmployeeSalaryDto>> GetAllEmployeesWithSalaryAsync()
        {
            var employees = await _context.Users
                .Include(u => u.Department)
                .Include(u => u.EmploymentContracts)
                .Select(u => new EmployeeSalaryDto
                {
                    UserId = u.UserId,
                    FullName = u.FullName,
                    Email = u.Email,
                    Phone = u.Phone ?? "",
                    DepartmentName = u.Department.DepartmentName,
                    Role = u.Role,
                    Level = "Middle", // You may want to add Level to User model
                    BaseSalary = u.EmploymentContracts
                        .OrderByDescending(c => c.StartDate)
                        .Select(c => c.SalaryRate)
                        .FirstOrDefault(),
                    Status = u.EmploymentContracts.Any() ? "Đã gán" : "Chờ gán lương",
                    ContractId = u.EmploymentContracts
                        .OrderByDescending(c => c.StartDate)
                        .Select(c => (int?)c.ContractId)
                        .FirstOrDefault(),
                    ContractType = u.EmploymentContracts
                        .OrderByDescending(c => c.StartDate)
                        .Select(c => c.ContractType)
                        .FirstOrDefault(),
                    SalaryType = u.EmploymentContracts
                        .OrderByDescending(c => c.StartDate)
                        .Select(c => c.SalaryType)
                        .FirstOrDefault()
                })
                .ToListAsync();

            return employees;
        }

        public async Task<EmployeeSalaryDto?> GetEmployeeSalaryByIdAsync(string userId)
        {
            var employee = await _context.Users
                .Include(u => u.Department)
                .Include(u => u.EmploymentContracts)
                .Where(u => u.UserId == userId)
                .Select(u => new EmployeeSalaryDto
                {
                    UserId = u.UserId,
                    FullName = u.FullName,
                    Email = u.Email,
                    Phone = u.Phone ?? "",
                    DepartmentName = u.Department.DepartmentName,
                    Role = u.Role,
                    Level = "Middle",
                    BaseSalary = u.EmploymentContracts
                        .OrderByDescending(c => c.StartDate)
                        .Select(c => c.SalaryRate)
                        .FirstOrDefault(),
                    Status = u.EmploymentContracts.Any() ? "Đã gán" : "Chờ gán lương",
                    ContractId = u.EmploymentContracts
                        .OrderByDescending(c => c.StartDate)
                        .Select(c => (int?)c.ContractId)
                        .FirstOrDefault(),
                    ContractType = u.EmploymentContracts
                        .OrderByDescending(c => c.StartDate)
                        .Select(c => c.ContractType)
                        .FirstOrDefault(),
                    SalaryType = u.EmploymentContracts
                        .OrderByDescending(c => c.StartDate)
                        .Select(c => c.SalaryType)
                        .FirstOrDefault()
                })
                .FirstOrDefaultAsync();

            return employee;
        }

        public async Task<EmployeeSalaryDto> AssignSalaryToEmployeeAsync(AssignSalaryDto dto)
        {
            var contract = new EmploymentContract
            {
                UserId = dto.UserId,
                ContractType = dto.ContractType,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                SalaryType = dto.SalaryType,
                SalaryRate = dto.BaseSalary,
                ContractStatus = "Active"
            };

            _context.EmploymentContracts.Add(contract);
            await _context.SaveChangesAsync();

            return await GetEmployeeSalaryByIdAsync(dto.UserId) ?? new EmployeeSalaryDto();
        }

        public async Task<EmployeeSalaryDto?> UpdateEmployeeSalaryAsync(UpdateEmployeeSalaryDto dto)
        {
            var contract = await _context.EmploymentContracts.FindAsync(dto.ContractId);
            if (contract == null) return null;

            if (dto.BaseSalary.HasValue) contract.SalaryRate = dto.BaseSalary;
            if (dto.SalaryType != null) contract.SalaryType = dto.SalaryType;
            if (dto.ContractType != null) contract.ContractType = dto.ContractType;

            await _context.SaveChangesAsync();

            return await GetEmployeeSalaryByIdAsync(contract.UserId ?? "");
        }

        public async Task<SalaryAssignmentSummaryDto> GetSalaryAssignmentSummaryAsync()
        {
            var allUsers = await _context.Users.ToListAsync();
            var usersWithContracts = await _context.EmploymentContracts
                .Select(c => c.UserId)
                .Distinct()
                .ToListAsync();

            var totalSalary = await _context.EmploymentContracts
                .Where(c => c.SalaryType == "Monthly")
                .SumAsync(c => c.SalaryRate ?? 0);

            return new SalaryAssignmentSummaryDto
            {
                AssignedEmployees = usersWithContracts.Count,
                UnassignedEmployees = allUsers.Count - usersWithContracts.Count,
                TotalMonthlySalary = totalSalary
            };
        }

        #endregion

        #region Dashboard

        public async Task<HRDashboardSummaryDto> GetDashboardSummaryAsync()
        {
            // Get total employees
            var totalEmployees = await _context.Users
                .Where(u => u.Status == "Active")
                .CountAsync();

            // Get total monthly salary
            var totalMonthlySalary = await _context.EmploymentContracts
                .Where(c => c.ContractStatus == "Active" && c.SalaryType == "Monthly")
                .SumAsync(c => c.SalaryRate ?? 0);

            // Get total benefit policies (global policies without userId)
            var totalBenefitPolicies = await _context.BenefitAssignments
                .Where(b => b.UserId == null)
                .CountAsync();

            // Get total salary levels (distinct salary policies)
            var totalSalaryLevels = await _context.SalaryPolicies
                .CountAsync();

            // Get department salary distribution
            var departmentSalaries = await _context.Departments
                .Select(d => new
                {
                    d.DepartmentName,
                    EmployeeCount = d.Users.Count(u => u.Status == "Active"),
                    TotalSalary = d.Users
                        .Where(u => u.Status == "Active")
                        .SelectMany(u => u.EmploymentContracts
                            .Where(c => c.ContractStatus == "Active" && c.SalaryType == "Monthly"))
                        .Sum(c => c.SalaryRate ?? 0)
                })
                .Where(d => d.EmployeeCount > 0)
                .ToListAsync();

            var maxSalary = departmentSalaries.Any() ? departmentSalaries.Max(d => d.TotalSalary) : 1;

            var departmentSalaryDtos = departmentSalaries
                .Select(d => new DepartmentSalaryDto
                {
                    DepartmentName = d.DepartmentName,
                    EmployeeCount = d.EmployeeCount,
                    TotalSalary = d.TotalSalary,
                    Percentage = maxSalary > 0 ? (d.TotalSalary / maxSalary) * 100 : 0
                })
                .OrderByDescending(d => d.TotalSalary)
                .ToList();

            // Get recent activities (simplified - using benefit and salary policy changes)
            var recentActivities = new List<RecentActivityDto>();

            // Recent benefit policies
            var recentBenefits = await _context.BenefitAssignments
                .Where(b => b.UserId == null)
                .OrderByDescending(b => b.BenefitAssignmentId)
                .Take(3)
                .ToListAsync();

            foreach (var benefit in recentBenefits)
            {
                recentActivities.Add(new RecentActivityDto
                {
                    ActivityText = $"Thêm chính sách {benefit.BenefitType}: {benefit.BenefitName}",
                    ActivityTime = DateTime.Now.AddHours(-2), // Mock time - in real app would track creation time
                    ActivityType = "benefit"
                });
            }

            // Recent salary policies
            var recentSalaries = await _context.SalaryPolicies
                .OrderByDescending(s => s.PolicyId)
                .Take(2)
                .ToListAsync();

            foreach (var salary in recentSalaries)
            {
                var roleText = !string.IsNullOrEmpty(salary.RoleId) ? salary.RoleId : "Các vị trí";
                recentActivities.Add(new RecentActivityDto
                {
                    ActivityText = $"Cập nhật cấu trúc lương cho {roleText}",
                    ActivityTime = DateTime.Now.AddHours(-5), // Mock time
                    ActivityType = "salary"
                });
            }

            recentActivities = recentActivities
                .OrderByDescending(a => a.ActivityTime)
                .Take(5)
                .ToList();

            return new HRDashboardSummaryDto
            {
                TotalEmployees = totalEmployees,
                TotalMonthlySalary = totalMonthlySalary,
                TotalBenefitPolicies = totalBenefitPolicies,
                TotalSalaryLevels = totalSalaryLevels,
                DepartmentSalaries = departmentSalaryDtos,
                RecentActivities = recentActivities
            };
        }

        #endregion
    }
}
