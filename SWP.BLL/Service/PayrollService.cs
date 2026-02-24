using Microsoft.EntityFrameworkCore;
using SWP.BLL.DTOs.Payroll;
using SWP.BLL.IService;
using SWP.DAL.Models;

namespace SWP.BLL.Service
{
    public class PayrollService : IPayrollService
    {
        private readonly HrmSystemContext _context;

        public PayrollService(HrmSystemContext context)
        {
            _context = context;
        }

        public List<PayrollPeriodDto> GetAvailablePayrollPeriods()
        {
            var periods = _context.PayrollPeriods
                .Where(p => p.Status == "Completed" || p.Status == "Active")
                .OrderByDescending(p => p.StartDate)
                .Select(p => new PayrollPeriodDto
                {
                    PeriodId = p.PeriodId,
                    PeriodName = p.PeriodName ?? "",
                    StartDate = p.StartDate ?? DateOnly.MinValue,
                    EndDate = p.EndDate ?? DateOnly.MinValue,
                    Status = p.Status ?? ""
                })
                .ToList();

            return periods;
        }

        public PayrollDetailDto GetPayrollDetail(string userId, int periodId)
        {
            var payroll = _context.Payrolls
                .Include(p => p.User)
                    .ThenInclude(u => u!.Department)
                .Include(p => p.Period)
                .Include(p => p.PayrollItems)
                .FirstOrDefault(p => p.UserId == userId && p.PeriodId == periodId);

            if (payroll == null)
            {
                throw new KeyNotFoundException("Không tìm thấy phiếu lương cho kỳ này");
            }

            // Lấy thông tin chấm công
            var attendanceSummary = _context.AttendanceSummaries
                .FirstOrDefault(a => a.UserId == userId && a.PeriodId == periodId);

            var workingDays = attendanceSummary?.TotalWorkingDays ?? 0;
            var totalDays = 22; // Mặc định 22 ngày

            // Lấy thông tin KPI
            var kpiBonus = _context.KpiEvaluations
                .Where(k => k.UserId == userId && k.PeriodId == periodId)
                .Sum(k => k.BonusAmount ?? 0);

            // Tính toán các khoản khấu trừ
            var baseSalary = payroll.BaseSalary ?? 0;
            var totalIncome = baseSalary + (payroll.BonusAmount ?? 0) + (payroll.Otamount ?? 0);
            
            // Lấy các khoản phụ từ PayrollItems
            var allowanceItems = payroll.PayrollItems
                .Where(i => i.ItemType == "Allowance")
                .ToList();
            
            var totalAllowance = allowanceItems.Sum(i => i.Amount ?? 0);
            totalIncome += totalAllowance;

            // Tính bảo hiểm xã hội (9% lương cơ bản)
            var socialInsurance = baseSalary * 0.09m;
            
            // Tính bảo hiểm y tế (1.5% lương cơ bản)
            var healthInsurance = baseSalary * 0.015m;
            
            // Lấy thuế TNCN từ PayrollItems hoặc tính toán
            var taxItem = payroll.PayrollItems
                .FirstOrDefault(i => i.ItemType == "Tax");
            var personalIncomeTax = taxItem?.Amount ?? CalculatePersonalIncomeTax(totalIncome - socialInsurance - healthInsurance);

            var totalDeduction = socialInsurance + healthInsurance + Math.Abs(personalIncomeTax);

            var dto = new PayrollDetailDto
            {
                PayrollId = payroll.PayrollId,
                UserId = payroll.UserId ?? "",
                FullName = payroll.User?.FullName ?? "",
                Role = payroll.User?.Role ?? "",
                DepartmentName = payroll.User?.Department?.DepartmentName ?? "",
                PeriodName = payroll.Period?.PeriodName ?? "",
                StartDate = payroll.Period?.StartDate ?? DateOnly.MinValue,
                EndDate = payroll.Period?.EndDate ?? DateOnly.MinValue,
                WorkingDays = workingDays,
                TotalDays = totalDays,
                
                BaseSalary = baseSalary,
                KpiBonus = kpiBonus,
                Allowance = totalAllowance,
                OvertimeAmount = payroll.Otamount ?? 0,
                TotalIncome = totalIncome,
                
                SocialInsurance = socialInsurance,
                HealthInsurance = healthInsurance,
                PersonalIncomeTax = Math.Abs(personalIncomeTax),
                TotalDeduction = totalDeduction,
                
                NetSalary = payroll.NetSalary ?? 0,
                PaidAt = payroll.PaidAt,
                
                AdditionalItems = payroll.PayrollItems
                    .Select(i => new PayrollItemDto
                    {
                        ItemType = i.ItemType ?? "",
                        Description = i.Description ?? "",
                        Amount = i.Amount ?? 0
                    })
                    .ToList()
            };

            return dto;
        }

        public PayrollDetailDto? GetLatestPayroll(string userId)
        {
            var latestPayroll = _context.Payrolls
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.Period!.StartDate)
                .FirstOrDefault();

            if (latestPayroll == null)
            {
                return null;
            }

            return GetPayrollDetail(userId, latestPayroll.PeriodId ?? 0);
        }

        /// <summary>
        /// Tính thuế thu nhập cá nhân theo lũy tiến từng phần
        /// </summary>
        private decimal CalculatePersonalIncomeTax(decimal taxableIncome)
        {
            // Giảm trừ bản thân: 11 triệu
            decimal personalDeduction = 11_000_000m;
            decimal income = taxableIncome - personalDeduction;

            if (income <= 0) return 0;

            decimal tax = 0;

            // Bậc 1: đến 5 triệu - 5%
            if (income <= 5_000_000m)
            {
                tax = income * 0.05m;
            }
            // Bậc 2: trên 5 triệu đến 10 triệu - 10%
            else if (income <= 10_000_000m)
            {
                tax = 5_000_000m * 0.05m + (income - 5_000_000m) * 0.10m;
            }
            // Bậc 3: trên 10 triệu đến 18 triệu - 15%
            else if (income <= 18_000_000m)
            {
                tax = 5_000_000m * 0.05m + 5_000_000m * 0.10m + (income - 10_000_000m) * 0.15m;
            }
            // Bậc 4: trên 18 triệu đến 32 triệu - 20%
            else if (income <= 32_000_000m)
            {
                tax = 5_000_000m * 0.05m + 5_000_000m * 0.10m + 8_000_000m * 0.15m + (income - 18_000_000m) * 0.20m;
            }
            // Bậc 5: trên 32 triệu đến 52 triệu - 25%
            else if (income <= 52_000_000m)
            {
                tax = 5_000_000m * 0.05m + 5_000_000m * 0.10m + 8_000_000m * 0.15m + 14_000_000m * 0.20m + (income - 32_000_000m) * 0.25m;
            }
            // Bậc 6: trên 52 triệu đến 80 triệu - 30%
            else if (income <= 80_000_000m)
            {
                tax = 5_000_000m * 0.05m + 5_000_000m * 0.10m + 8_000_000m * 0.15m + 14_000_000m * 0.20m + 20_000_000m * 0.25m + (income - 52_000_000m) * 0.30m;
            }
            // Bậc 7: trên 80 triệu - 35%
            else
            {
                tax = 5_000_000m * 0.05m + 5_000_000m * 0.10m + 8_000_000m * 0.15m + 14_000_000m * 0.20m + 20_000_000m * 0.25m + 28_000_000m * 0.30m + (income - 80_000_000m) * 0.35m;
            }

            return tax;
        }
    }
}
