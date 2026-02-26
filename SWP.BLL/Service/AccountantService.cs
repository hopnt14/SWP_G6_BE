using SWP.BLL.DTOs.Payroll;
using SWP.BLL.IService;
using SWP.DAL.Models;
using System.Text;

namespace SWP.BLL.Service
{
    public class AccountantService : IAccountantService
    {
        private readonly HrmSystemContext _context;

        public AccountantService(HrmSystemContext context)
        {
            _context = context;
        }

        public List<SalaryInputDto> GetSalaryInputs(int periodId, string? departmentFilter = null)
        {
            // Get period info
            var period = _context.PayrollPeriods.FirstOrDefault(p => p.PeriodId == periodId);
            if (period == null) return new List<SalaryInputDto>();

            // Get all active employees
            var query = _context.Users
                .Where(u => u.Status == "Active");

            if (!string.IsNullOrEmpty(departmentFilter))
            {
                query = query.Where(u => u.Department.DepartmentName == departmentFilter);
            }

            var employees = query.ToList();
            var result = new List<SalaryInputDto>();

            foreach (var emp in employees)
            {
                // Get attendance data
                var attendance = _context.AttendanceSummaries
                    .FirstOrDefault(a => a.UserId == emp.UserId && a.PeriodId == periodId);

                // Get KPI data
                var kpi = _context.KpiEvaluations
                    .FirstOrDefault(k => k.UserId == emp.UserId && k.PeriodId == periodId);

                // Get latest contract for base salary
                var contract = _context.EmploymentContracts
                    .Where(c => c.UserId == emp.UserId && c.ContractStatus == "Active")
                    .OrderByDescending(c => c.StartDate)
                    .FirstOrDefault();

                // Check if already calculated
                var existingPayroll = _context.Payrolls
                    .FirstOrDefault(p => p.UserId == emp.UserId && p.PeriodId == periodId);

                result.Add(new SalaryInputDto
                {
                    UserId = emp.UserId,
                    EmployeeCode = emp.UserId,
                    FullName = emp.FullName,
                    Position = emp.Role,
                    DepartmentName = emp.Department?.DepartmentName ?? "",
                    BaseSalary = contract?.SalaryRate ?? 0,
                    WorkingDays = attendance?.TotalWorkingDays ?? 0,
                    TotalDays = GetWorkingDaysInPeriod(period),
                    OvertimeHours = (decimal)(attendance?.TotalOthours ?? 0),
                    OvertimeMultiplier = 1.5m,
                    KpiScore = kpi?.TotalScore ?? 0,
                    IsCalculated = existingPayroll != null,
                    Status = existingPayroll != null ? "Đã tính" : "Chờ tính"
                });
            }

            return result;
        }

        public PayrollDetailDto CalculateSalary(SalaryCalculationRequestDto request, string accountantId)
        {
            var period = _context.PayrollPeriods.FirstOrDefault(p => p.PeriodId == request.PeriodId);
            var user = _context.Users.FirstOrDefault(u => u.UserId == request.UserId);
            
            if (period == null || user == null)
                throw new Exception("Period or User not found");

            // Get input data
            var attendance = _context.AttendanceSummaries
                .FirstOrDefault(a => a.UserId == request.UserId && a.PeriodId == request.PeriodId);
            
            var kpi = _context.KpiEvaluations
                .FirstOrDefault(k => k.UserId == request.UserId && k.PeriodId == request.PeriodId);
            
            var contract = _context.EmploymentContracts
                .Where(c => c.UserId == request.UserId && c.ContractStatus == "Active")
                .OrderByDescending(c => c.StartDate)
                .FirstOrDefault();

            var baseSalary = contract?.SalaryRate ?? 0;
            var workingDays = attendance?.TotalWorkingDays ?? 0;
            var totalDays = GetWorkingDaysInPeriod(period);
            var otHours = (decimal)(attendance?.TotalOthours ?? 0);
            var kpiScore = kpi?.TotalScore ?? 0;

            // Calculate amounts
            var actualBaseSalary = baseSalary * workingDays / totalDays;
            var hourlyRate = baseSalary / (totalDays * 8); // 8 hours per day
            var otAmount = hourlyRate * otHours * 1.5m;
            var kpiBonus = kpi?.BonusAmount ?? 0;
            
            // Get benefit assignments (allowances and bonuses)
            var benefits = _context.BenefitAssignments
                .Where(b => b.UserId == request.UserId)
                .Sum(b => b.Amount ?? 0);

            var totalIncome = actualBaseSalary + otAmount + kpiBonus + benefits;

            // Calculate deductions
            var socialInsurance = totalIncome * 0.08m; // 8%
            var healthInsurance = totalIncome * 0.015m; // 1.5%
            var personalIncomeTax = CalculateIncomeTax(totalIncome - socialInsurance - healthInsurance);
            var totalDeduction = socialInsurance + healthInsurance + personalIncomeTax;

            var netSalary = totalIncome - totalDeduction;

            // Save or update payroll
            var payroll = _context.Payrolls
                .FirstOrDefault(p => p.UserId == request.UserId && p.PeriodId == request.PeriodId);

            if (payroll == null)
            {
                payroll = new Payroll
                {
                    UserId = request.UserId,
                    PeriodId = request.PeriodId,
                    BaseSalary = actualBaseSalary,
                    Otamount = otAmount,
                    BonusAmount = kpiBonus + benefits,
                    NetSalary = netSalary,
                    CalculatedBy = accountantId
                };
                _context.Payrolls.Add(payroll);
            }
            else
            {
                payroll.BaseSalary = actualBaseSalary;
                payroll.Otamount = otAmount;
                payroll.BonusAmount = kpiBonus + benefits;
                payroll.NetSalary = netSalary;
            }

            _context.SaveChanges();

            return new PayrollDetailDto
            {
                PayrollId = payroll.PayrollId,
                UserId = user.UserId,
                FullName = user.FullName,
                Role = user.Role,
                DepartmentName = user.Department?.DepartmentName ?? "",
                PeriodName = period.PeriodName ?? "",
                StartDate = period.StartDate ?? DateOnly.FromDateTime(DateTime.Now),
                EndDate = period.EndDate ?? DateOnly.FromDateTime(DateTime.Now),
                WorkingDays = workingDays,
                TotalDays = totalDays,
                BaseSalary = actualBaseSalary,
                KpiBonus = kpiBonus,
                Allowance = benefits,
                OvertimeAmount = otAmount,
                TotalIncome = totalIncome,
                SocialInsurance = socialInsurance,
                HealthInsurance = healthInsurance,
                PersonalIncomeTax = personalIncomeTax,
                TotalDeduction = totalDeduction,
                NetSalary = netSalary,
                PaidAt = payroll.PaidAt
            };
        }

        public void CalculateAllSalaries(int periodId, string accountantId)
        {
            var inputs = GetSalaryInputs(periodId);
            foreach (var input in inputs.Where(i => !i.IsCalculated))
            {
                CalculateSalary(new SalaryCalculationRequestDto
                {
                    UserId = input.UserId,
                    PeriodId = periodId
                }, accountantId);
            }
        }

        public PayrollSummaryDto GetPayrollSummary(int periodId, string? departmentFilter = null)
        {
            var query = _context.Payrolls.Where(p => p.PeriodId == periodId);
            
            if (!string.IsNullOrEmpty(departmentFilter))
            {
                query = query.Where(p => p.User!.Department.DepartmentName == departmentFilter);
            }

            var payrolls = query.ToList();
            var details = new List<PayrollDetailDto>();

            foreach (var p in payrolls)
            {
                var user = _context.Users.FirstOrDefault(u => u.UserId == p.UserId);
                var period = _context.PayrollPeriods.FirstOrDefault(pp => pp.PeriodId == p.PeriodId);
                var attendance = _context.AttendanceSummaries
                    .FirstOrDefault(a => a.UserId == p.UserId && a.PeriodId == periodId);

                if (user == null || period == null) continue;

                var totalIncome = (p.BaseSalary ?? 0) + (p.Otamount ?? 0) + (p.BonusAmount ?? 0);
                var totalDeduction = totalIncome * 0.095m + CalculateIncomeTax(totalIncome * 0.905m);

                details.Add(new PayrollDetailDto
                {
                    PayrollId = p.PayrollId,
                    UserId = user.UserId,
                    FullName = user.FullName,
                    Role = user.Role,
                    DepartmentName = user.Department?.DepartmentName ?? "",
                    PeriodName = period.PeriodName ?? "",
                    StartDate = period.StartDate ?? DateOnly.FromDateTime(DateTime.Now),
                    EndDate = period.EndDate ?? DateOnly.FromDateTime(DateTime.Now),
                    WorkingDays = attendance?.TotalWorkingDays ?? 0,
                    TotalDays = GetWorkingDaysInPeriod(period),
                    BaseSalary = p.BaseSalary ?? 0,
                    OvertimeAmount = p.Otamount ?? 0,
                    KpiBonus = p.BonusAmount ?? 0,
                    TotalIncome = totalIncome,
                    TotalDeduction = totalDeduction,
                    NetSalary = p.NetSalary ?? 0,
                    PaidAt = p.PaidAt
                });
            }

            return new PayrollSummaryDto
            {
                TotalEmployees = details.Count,
                TotalIncome = details.Sum(d => d.TotalIncome),
                TotalDeduction = details.Sum(d => d.TotalDeduction),
                TotalNetSalary = details.Sum(d => d.NetSalary),
                Payrolls = details
            };
        }

        public byte[] ExportPayroll(int periodId, string format)
        {
            var summary = GetPayrollSummary(periodId);
            
            if (format.ToLower() == "excel")
            {
                // TODO: Install EPPlus or ClosedXML package for Excel export
                // For now, return CSV format
                return GeneratePayrollCsv(summary);
            }
            else if (format.ToLower() == "pdf")
            {
                // TODO: Install iTextSharp or QuestPDF package for PDF export
                // For now, return CSV format
                return GeneratePayrollCsv(summary);
            }
            
            return GeneratePayrollCsv(summary);
        }

        private byte[] GeneratePayrollCsv(PayrollSummaryDto summary)
        {
            var sb = new StringBuilder();
            
            // Header with BOM for Vietnamese characters
            sb.AppendLine("Mã NV,Họ tên,Chức vụ,Phòng ban,Số ngày công,Lương cơ bản,Thưởng KPI,Phụ cấp,Tăng ca,Thu nhập,BHXH,BHYT,Thuế TNCN,Tổng khấu trừ,Thực nhận");
            
            foreach (var payroll in summary.Payrolls)
            {
                sb.AppendLine($"{payroll.UserId}," +
                             $"\"{payroll.FullName}\"," +
                             $"\"{payroll.Role}\"," +
                             $"\"{payroll.DepartmentName}\"," +
                             $"{payroll.WorkingDays}/{payroll.TotalDays}," +
                             $"{payroll.BaseSalary:N0}," +
                             $"{payroll.KpiBonus:N0}," +
                             $"{payroll.Allowance:N0}," +
                             $"{payroll.OvertimeAmount:N0}," +
                             $"{payroll.TotalIncome:N0}," +
                             $"{payroll.SocialInsurance:N0}," +
                             $"{payroll.HealthInsurance:N0}," +
                             $"{payroll.PersonalIncomeTax:N0}," +
                             $"{payroll.TotalDeduction:N0}," +
                             $"{payroll.NetSalary:N0}");
            }
            
            // Add UTF-8 BOM for proper Vietnamese character display in Excel
            var preamble = Encoding.UTF8.GetPreamble();
            var content = Encoding.UTF8.GetBytes(sb.ToString());
            var result = new byte[preamble.Length + content.Length];
            Buffer.BlockCopy(preamble, 0, result, 0, preamble.Length);
            Buffer.BlockCopy(content, 0, result, preamble.Length, content.Length);
            
            return result;
        }

        public PaymentSummaryDto GetPaymentSummary(int periodId, string? statusFilter = null)
        {
            var payrolls = _context.Payrolls.Where(p => p.PeriodId == periodId).ToList();
            var payments = new List<PaymentConfirmationDto>();

            foreach (var p in payrolls)
            {
                var user = _context.Users.FirstOrDefault(u => u.UserId == p.UserId);
                if (user == null) continue;

                var isPaid = p.PaidAt != null;
                var status = isPaid ? "Đã chi trả" : "Chờ chi trả";

                if (!string.IsNullOrEmpty(statusFilter) && status != statusFilter)
                    continue;

                // Mock bank info - in real app, get from user profile
                payments.Add(new PaymentConfirmationDto
                {
                    PayrollId = p.PayrollId,
                    EmployeeCode = user.UserId,
                    FullName = user.FullName,
                    DepartmentName = user.Department?.DepartmentName ?? "",
                    BankName = "Vietcombank", // Mock
                    BankAccountNumber = "1234567890", // Mock
                    NetSalary = p.NetSalary ?? 0,
                    PaymentStatus = status,
                    PaidAt = p.PaidAt
                });
            }

            var pending = payments.Where(p => p.PaymentStatus == "Chờ chi trả").ToList();
            var paid = payments.Where(p => p.PaymentStatus == "Đã chi trả").ToList();

            return new PaymentSummaryDto
            {
                PendingCount = pending.Count,
                PaidCount = paid.Count,
                PendingAmount = pending.Sum(p => p.NetSalary),
                PaidAmount = paid.Sum(p => p.NetSalary),
                Payments = payments
            };
        }

        public void ConfirmPayment(int payrollId)
        {
            var payroll = _context.Payrolls.FirstOrDefault(p => p.PayrollId == payrollId);
            if (payroll != null)
            {
                payroll.PaidAt = DateTime.Now;
                _context.SaveChanges();
            }
        }

        public void ConfirmAllPayments(int periodId)
        {
            var payrolls = _context.Payrolls
                .Where(p => p.PeriodId == periodId && p.PaidAt == null)
                .ToList();

            foreach (var payroll in payrolls)
            {
                payroll.PaidAt = DateTime.Now;
            }

            _context.SaveChanges();
        }

        public byte[] ExportBankFile(int periodId)
        {
            var payments = GetPaymentSummary(periodId, "Chờ chi trả");
            var sb = new StringBuilder();
            
            // Standard bank transfer file format (CSV)
            sb.AppendLine("STT,Mã NV,Họ tên,Ngân hàng,Số tài khoản,Số tiền,Nội dung");
            
            int index = 1;
            foreach (var payment in payments.Payments)
            {
                sb.AppendLine($"{index}," +
                             $"{payment.EmployeeCode}," +
                             $"\"{payment.FullName}\"," +
                             $"\"{payment.BankName}\"," +
                             $"{payment.BankAccountNumber}," +
                             $"{payment.NetSalary:N0}," +
                             $"\"Luong thang {periodId}\"");
                index++;
            }
            
            // Add UTF-8 BOM for proper Vietnamese character display
            var preamble = Encoding.UTF8.GetPreamble();
            var content = Encoding.UTF8.GetBytes(sb.ToString());
            var result = new byte[preamble.Length + content.Length];
            Buffer.BlockCopy(preamble, 0, result, 0, preamble.Length);
            Buffer.BlockCopy(content, 0, result, preamble.Length, content.Length);
            
            return result;
        }

        // Helper methods
        private int GetWorkingDaysInPeriod(PayrollPeriod period)
        {
            // Simple calculation - in real app, exclude weekends and holidays
            if (!period.StartDate.HasValue || !period.EndDate.HasValue)
                return 22; // Default to 22 working days
            
            var start = period.StartDate.Value.ToDateTime(TimeOnly.MinValue);
            var end = period.EndDate.Value.ToDateTime(TimeOnly.MinValue);
            return (int)(end - start).TotalDays + 1;
        }

        private decimal CalculateIncomeTax(decimal taxableIncome)
        {
            // Progressive tax rates (Vietnam 2024)
            // Simplified - should use actual tax brackets
            if (taxableIncome <= 5_000_000) return 0;
            if (taxableIncome <= 10_000_000) return (taxableIncome - 5_000_000) * 0.05m;
            if (taxableIncome <= 18_000_000) return 250_000 + (taxableIncome - 10_000_000) * 0.10m;
            if (taxableIncome <= 32_000_000) return 1_050_000 + (taxableIncome - 18_000_000) * 0.15m;
            if (taxableIncome <= 52_000_000) return 3_150_000 + (taxableIncome - 32_000_000) * 0.20m;
            if (taxableIncome <= 80_000_000) return 7_150_000 + (taxableIncome - 52_000_000) * 0.25m;
            return 14_150_000 + (taxableIncome - 80_000_000) * 0.30m;
        }
    }
}
