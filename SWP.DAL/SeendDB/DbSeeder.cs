using Microsoft.Extensions.DependencyInjection;
using SWP.DAL.Models;

public static class DbSeeder
{
    public static void Seed(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HrmSystemContext>();

        // ===============================
        // 1. DEPARTMENTS
        // ===============================
        if (!context.Departments.Any(d => d.DepartmentId == "HR"))
        {
            context.Departments.Add(new Department { DepartmentId = "HR", DepartmentName = "Human Resources" });
        }

        if (!context.Departments.Any(d => d.DepartmentId == "IT"))
        {
            context.Departments.Add(new Department { DepartmentId = "IT", DepartmentName = "IT Department" });
        }

        if (!context.Departments.Any(d => d.DepartmentId == "FIN"))
        {
            context.Departments.Add(new Department { DepartmentId = "FIN", DepartmentName = "Financial Department" });
        }

        context.SaveChanges();

        // ===============================
        // 2. HR 
        // ===============================
        if (!context.Users.Any(u => u.UserId == "HR01"))
        {
            context.Users.Add(new User
            {
                UserId = "HR01",
                Email = "hr@gmail.com",
                FullName = "HR Admin",
                Role = "HR",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                DepartmentId = "HR",
                Status = "Active",
                HireDate = DateOnly.FromDateTime(DateTime.Now),
                DateOfBirth = new DateOnly(1990, 1, 1)
            });
        }

        // ===============================
        // 3. ACCOUNTANT
        // ===============================
        if (!context.Users.Any(u => u.UserId == "ACC01"))
        {
            context.Users.Add(new User
            {
                UserId = "ACC01",
                Email = "acc@gmail.com",
                FullName = "Accountant Main",
                Role = "Accountant",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                DepartmentId = "FIN",
                Status = "Active",
                HireDate = DateOnly.FromDateTime(DateTime.Now),
                DateOfBirth = new DateOnly(1992, 2, 2)
            });
        }

        // ===============================
        // 4. DEPARTMENT MANAGER
        // ===============================
        if (!context.Users.Any(u => u.UserId == "MGR01"))
        {
            var manager = new User
            {
                UserId = "MGR01",
                Email = "manager@gmail.com",
                FullName = "IT Manager",
                Role = "Manager",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                DepartmentId = "IT",
                Status = "Active",
                HireDate = DateOnly.FromDateTime(DateTime.Now),
                DateOfBirth = new DateOnly(1985, 5, 5)
            };
            context.Users.Add(manager);
            context.SaveChanges();

            // Gán manager cho phòng IT
            var itDept = context.Departments.FirstOrDefault(d => d.DepartmentId == "IT");
            if (itDept != null)
            {
                itDept.ManagerId = manager.UserId;
            }
        }

        // = :==============================
        // 5. EMPLOYEES (ACTIVE)
        // ===============================
        if (!context.Users.Any(u => u.UserId == "EMP01"))
        {
            context.Users.Add(new User
            {
                UserId = "EMP01",
                Email = "emp1@gmail.com",
                FullName = "Employee One",
                Role = "Employee",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                DepartmentId = "IT",
                Status = "Active",
                HireDate = DateOnly.FromDateTime(DateTime.Now),
                DateOfBirth = new DateOnly(2000, 3, 3)
            });
        }

        if (!context.Users.Any(u => u.UserId == "EMP02"))
        {
            context.Users.Add(new User
            {
                UserId = "EMP02",
                Email = "emp2@gmail.com",
                FullName = "Employee Two",
                Role = "Employee",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                DepartmentId = "IT",
                Status = "Active",
                HireDate = DateOnly.FromDateTime(DateTime.Now),
                DateOfBirth = new DateOnly(2001, 4, 4)
            });
        }

        // ===============================
        // 6. EMPLOYEE INACTIVE (TEST LOGIN)
        // ===============================
        if (!context.Users.Any(u => u.UserId == "EMP99"))
        {
            context.Users.Add(new User
            {
                UserId = "EMP99",
                Email = "inactive@gmail.com",
                FullName = "Inactive Employee",
                Role = "Employee",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                DepartmentId = "IT",
                Status = "Inactive",
                HireDate = DateOnly.FromDateTime(DateTime.Now),
                DateOfBirth = new DateOnly(2002, 6, 6)
            });
        }

        context.SaveChanges();

        // ===============================
        // 7. PAYROLL PERIODS
        // ===============================
        if (!context.PayrollPeriods.Any(p => p.PeriodName == "2026-01"))
        {
            context.PayrollPeriods.Add(new PayrollPeriod
            {
                PeriodName = "2026-01",
                StartDate = new DateOnly(2026, 1, 1),
                EndDate = new DateOnly(2026, 1, 31),
                Status = "Completed",
                CreatedAt = DateTime.Now
            });
        }

        if (!context.PayrollPeriods.Any(p => p.PeriodName == "2026-02"))
        {
            context.PayrollPeriods.Add(new PayrollPeriod
            {
                PeriodName = "2026-02",
                StartDate = new DateOnly(2026, 2, 1),
                EndDate = new DateOnly(2026, 2, 28),
                Status = "Active",
                CreatedAt = DateTime.Now
            });
        }

        context.SaveChanges();

        // ===============================
        // 8. PAYROLL DATA FOR EMP01
        // ===============================
        var period202601 = context.PayrollPeriods.FirstOrDefault(p => p.PeriodName == "2026-01");
        if (period202601 != null && !context.Payrolls.Any(p => p.UserId == "EMP01" && p.PeriodId == period202601.PeriodId))
        {
            var payroll = new Payroll
            {
                UserId = "EMP01",
                PeriodId = period202601.PeriodId,
                BaseSalary = 15000000m,
                Otamount = 2000000m,
                BonusAmount = 0m, // KPI bonus sẽ được thêm riêng
                PenaltyAmount = 0m,
                NetSalary = 16200000m,
                CalculatedBy = "ACC01",
                PaidAt = DateTime.Now
            };
            context.Payrolls.Add(payroll);
            context.SaveChanges();

            // Thêm PayrollItems
            context.PayrollItems.AddRange(new[]
            {
                new PayrollItem
                {
                    PayrollId = payroll.PayrollId,
                    ItemType = "Allowance",
                    Description = "Phụ cấp",
                    Amount = 1500000m
                },
                new PayrollItem
                {
                    PayrollId = payroll.PayrollId,
                    ItemType = "Tax",
                    Description = "Thuế TNCN",
                    Amount = -3725000m
                }
            });

            // Thêm AttendanceSummary
            if (!context.AttendanceSummaries.Any(a => a.UserId == "EMP01" && a.PeriodId == period202601.PeriodId))
            {
                context.AttendanceSummaries.Add(new AttendanceSummary
                {
                    UserId = "EMP01",
                    PeriodId = period202601.PeriodId,
                    TotalWorkingDays = 22,
                    TotalWorkingHours = 176m,
                    TotalOthours = 16m,
                    LateMinutes = 0,
                    AbsentDays = 0,
                    CreatedAt = DateTime.Now
                });
            }

            // Thêm KPI Evaluation
            if (!context.KpiEvaluations.Any(k => k.UserId == "EMP01" && k.PeriodId == period202601.PeriodId))
            {
                context.KpiEvaluations.Add(new KpiEvaluation
                {
                    UserId = "EMP01",
                    PeriodId = period202601.PeriodId,
                    TotalScore = 90m,
                    BonusAmount = 3000000m,
                    EvaluatedBy = "MGR01",
                    CreatedAt = DateTime.Now
                });
            }
        }

        // ===============================
        // 9. PAYROLL DATA FOR EMP01 - PERIOD 2026-02
        // ===============================
        var period202602 = context.PayrollPeriods.FirstOrDefault(p => p.PeriodName == "2026-02");
        if (period202602 != null && !context.Payrolls.Any(p => p.UserId == "EMP01" && p.PeriodId == period202602.PeriodId))
        {
            var payroll = new Payroll
            {
                UserId = "EMP01",
                PeriodId = period202602.PeriodId,
                BaseSalary = 15000000m,
                Otamount = 1500000m,
                BonusAmount = 0m,
                PenaltyAmount = 0m,
                NetSalary = 15850000m,
                CalculatedBy = "ACC01",
                PaidAt = null // Chưa thanh toán
            };
            context.Payrolls.Add(payroll);
            context.SaveChanges();

            // Thêm PayrollItems
            context.PayrollItems.AddRange(new[]
            {
                new PayrollItem
                {
                    PayrollId = payroll.PayrollId,
                    ItemType = "Allowance",
                    Description = "Phụ cấp ăn trưa",
                    Amount = 1200000m
                },
                new PayrollItem
                {
                    PayrollId = payroll.PayrollId,
                    ItemType = "Allowance",
                    Description = "Phụ cấp điện thoại",
                    Amount = 500000m
                },
                new PayrollItem
                {
                    PayrollId = payroll.PayrollId,
                    ItemType = "Tax",
                    Description = "Thuế TNCN",
                    Amount = -3500000m
                }
            });

            // Thêm AttendanceSummary
            if (!context.AttendanceSummaries.Any(a => a.UserId == "EMP01" && a.PeriodId == period202602.PeriodId))
            {
                context.AttendanceSummaries.Add(new AttendanceSummary
                {
                    UserId = "EMP01",
                    PeriodId = period202602.PeriodId,
                    TotalWorkingDays = 20,
                    TotalWorkingHours = 160m,
                    TotalOthours = 12m,
                    LateMinutes = 15,
                    AbsentDays = 0,
                    CreatedAt = DateTime.Now
                });
            }

            // Thêm KPI Evaluation
            if (!context.KpiEvaluations.Any(k => k.UserId == "EMP01" && k.PeriodId == period202602.PeriodId))
            {
                context.KpiEvaluations.Add(new KpiEvaluation
                {
                    UserId = "EMP01",
                    PeriodId = period202602.PeriodId,
                    TotalScore = 85m,
                    BonusAmount = 2500000m,
                    EvaluatedBy = "MGR01",
                    CreatedAt = DateTime.Now
                });
            }
        }

        // ===============================
        // 10. PAYROLL DATA FOR EMP02 - PERIOD 2026-01
        // ===============================
        if (period202601 != null && !context.Payrolls.Any(p => p.UserId == "EMP02" && p.PeriodId == period202601.PeriodId))
        {
            var payroll = new Payroll
            {
                UserId = "EMP02",
                PeriodId = period202601.PeriodId,
                BaseSalary = 12000000m,
                Otamount = 1500000m,
                BonusAmount = 0m,
                PenaltyAmount = 0m,
                NetSalary = 12950000m,
                CalculatedBy = "ACC01",
                PaidAt = DateTime.Now
            };
            context.Payrolls.Add(payroll);
            context.SaveChanges();

            // Thêm PayrollItems
            context.PayrollItems.AddRange(new[]
            {
                new PayrollItem
                {
                    PayrollId = payroll.PayrollId,
                    ItemType = "Allowance",
                    Description = "Phụ cấp",
                    Amount = 1200000m
                },
                new PayrollItem
                {
                    PayrollId = payroll.PayrollId,
                    ItemType = "Tax",
                    Description = "Thuế TNCN",
                    Amount = -2500000m
                }
            });

            // Thêm AttendanceSummary
            if (!context.AttendanceSummaries.Any(a => a.UserId == "EMP02" && a.PeriodId == period202601.PeriodId))
            {
                context.AttendanceSummaries.Add(new AttendanceSummary
                {
                    UserId = "EMP02",
                    PeriodId = period202601.PeriodId,
                    TotalWorkingDays = 22,
                    TotalWorkingHours = 176m,
                    TotalOthours = 12m,
                    LateMinutes = 0,
                    AbsentDays = 0,
                    CreatedAt = DateTime.Now
                });
            }

            // Thêm KPI Evaluation
            if (!context.KpiEvaluations.Any(k => k.UserId == "EMP02" && k.PeriodId == period202601.PeriodId))
            {
                context.KpiEvaluations.Add(new KpiEvaluation
                {
                    UserId = "EMP02",
                    PeriodId = period202601.PeriodId,
                    TotalScore = 88m,
                    BonusAmount = 2400000m,
                    EvaluatedBy = "MGR01",
                    CreatedAt = DateTime.Now
                });
            }
        }

        // ===============================
        // 11. PAYROLL DATA FOR EMP02 - PERIOD 2026-02
        // ===============================
        if (period202602 != null && !context.Payrolls.Any(p => p.UserId == "EMP02" && p.PeriodId == period202602.PeriodId))
        {
            var payroll = new Payroll
            {
                UserId = "EMP02",
                PeriodId = period202602.PeriodId,
                BaseSalary = 12000000m,
                Otamount = 1800000m,
                BonusAmount = 0m,
                PenaltyAmount = 0m,
                NetSalary = 13100000m,
                CalculatedBy = "ACC01",
                PaidAt = null // Chưa thanh toán
            };
            context.Payrolls.Add(payroll);
            context.SaveChanges();

            // Thêm PayrollItems
            context.PayrollItems.AddRange(new[]
            {
                new PayrollItem
                {
                    PayrollId = payroll.PayrollId,
                    ItemType = "Allowance",
                    Description = "Phụ cấp ăn trưa",
                    Amount = 1000000m
                },
                new PayrollItem
                {
                    PayrollId = payroll.PayrollId,
                    ItemType = "Allowance",
                    Description = "Phụ cấp điện thoại",
                    Amount = 500000m
                },
                new PayrollItem
                {
                    PayrollId = payroll.PayrollId,
                    ItemType = "Tax",
                    Description = "Thuế TNCN",
                    Amount = -2850000m
                }
            });

            // Thêm AttendanceSummary
            if (!context.AttendanceSummaries.Any(a => a.UserId == "EMP02" && a.PeriodId == period202602.PeriodId))
            {
                context.AttendanceSummaries.Add(new AttendanceSummary
                {
                    UserId = "EMP02",
                    PeriodId = period202602.PeriodId,
                    TotalWorkingDays = 21,
                    TotalWorkingHours = 168m,
                    TotalOthours = 14m,
                    LateMinutes = 10,
                    AbsentDays = 0,
                    CreatedAt = DateTime.Now
                });
            }

            // Thêm KPI Evaluation
            if (!context.KpiEvaluations.Any(k => k.UserId == "EMP02" && k.PeriodId == period202602.PeriodId))
            {
                context.KpiEvaluations.Add(new KpiEvaluation
                {
                    UserId = "EMP02",
                    PeriodId = period202602.PeriodId,
                    TotalScore = 92m,
                    BonusAmount = 3000000m,
                    EvaluatedBy = "MGR01",
                    CreatedAt = DateTime.Now
                });
            }
        }

        context.SaveChanges();
    }
}
