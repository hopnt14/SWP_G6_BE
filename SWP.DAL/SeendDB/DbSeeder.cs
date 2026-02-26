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

        // ===============================
        // 12. EVALUATION PERIODS
        // ===============================
        if (!context.EvaluationPeriods.Any(ep => ep.PeriodName == "Q1-2026"))
        {
            context.EvaluationPeriods.Add(new EvaluationPeriod
            {
                PeriodName = "Q1-2026",
                Description = "Đánh giá KPI Quý 1 năm 2026",
                StartDate = new DateOnly(2026, 1, 1),
                EndDate = new DateOnly(2026, 3, 31),
                Status = "Active",
                CreatedBy = "HR01",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            });
        }

        if (!context.EvaluationPeriods.Any(ep => ep.PeriodName == "Q4-2025"))
        {
            context.EvaluationPeriods.Add(new EvaluationPeriod
            {
                PeriodName = "Q4-2025",
                Description = "Đánh giá KPI Quý 4 năm 2025",
                StartDate = new DateOnly(2025, 10, 1),
                EndDate = new DateOnly(2025, 12, 31),
                Status = "Completed",
                CreatedBy = "HR01",
                CreatedAt = DateTime.Now.AddMonths(-3),
                UpdatedAt = DateTime.Now.AddMonths(-3)
            });
        }

        context.SaveChanges();

        // ===============================
        // 13. EVALUATION CRITERIA
        // ===============================
        if (!context.EvaluationCriteria.Any(ec => ec.CriteriaName == "Hoàn thành công việc"))
        {
            context.EvaluationCriteria.Add(new EvaluationCriterion
            {
                CriteriaName = "Hoàn thành công việc",
                Description = "Đánh giá mức độ hoàn thành các công việc được giao trong kỳ",
                MaxScore = 40,
                IsActive = true,
                CreatedAt = DateTime.Now
            });
        }

        if (!context.EvaluationCriteria.Any(ec => ec.CriteriaName == "Chất lượng code"))
        {
            context.EvaluationCriteria.Add(new EvaluationCriterion
            {
                CriteriaName = "Chất lượng code",
                Description = "Đánh giá chất lượng code: clean code, best practices, documentation",
                MaxScore = 30,
                IsActive = true,
                CreatedAt = DateTime.Now
            });
        }

        if (!context.EvaluationCriteria.Any(ec => ec.CriteriaName == "Làm việc nhóm"))
        {
            context.EvaluationCriteria.Add(new EvaluationCriterion
            {
                CriteriaName = "Làm việc nhóm",
                Description = "Khả năng phối hợp và làm việc cùng team",
                MaxScore = 20,
                IsActive = true,
                CreatedAt = DateTime.Now
            });
        }

        if (!context.EvaluationCriteria.Any(ec => ec.CriteriaName == "Sáng tạo và cải tiến"))
        {
            context.EvaluationCriteria.Add(new EvaluationCriterion
            {
                CriteriaName = "Sáng tạo và cải tiến",
                Description = "Đề xuất các giải pháp mới, cải tiến quy trình làm việc",
                MaxScore = 10,
                IsActive = true,
                CreatedAt = DateTime.Now
            });
        }

        context.SaveChanges();

        // ===============================
        // 14. EVALUATION CONFIGURATIONS
        // ===============================
        var periodQ1 = context.EvaluationPeriods.FirstOrDefault(p => p.PeriodName == "Q1-2026");
        if (periodQ1 != null)
        {
            var criteria1 = context.EvaluationCriteria.FirstOrDefault(c => c.CriteriaName == "Hoàn thành công việc");
            var criteria2 = context.EvaluationCriteria.FirstOrDefault(c => c.CriteriaName == "Chất lượng code");
            var criteria3 = context.EvaluationCriteria.FirstOrDefault(c => c.CriteriaName == "Làm việc nhóm");
            var criteria4 = context.EvaluationCriteria.FirstOrDefault(c => c.CriteriaName == "Sáng tạo và cải tiến");

            if (criteria1 != null && !context.EvaluationConfigurations.Any(ec => ec.PeriodId == periodQ1.PeriodId && ec.CriteriaId == criteria1.CriteriaId))
            {
                context.EvaluationConfigurations.Add(new EvaluationConfiguration
                {
                    PeriodId = periodQ1.PeriodId,
                    CriteriaId = criteria1.CriteriaId,
                    Weight = 40, // 40%
                    Policy = "Hoàn thành ít nhất 90% công việc được giao",
                    CreatedAt = DateTime.Now
                });
            }

            if (criteria2 != null && !context.EvaluationConfigurations.Any(ec => ec.PeriodId == periodQ1.PeriodId && ec.CriteriaId == criteria2.CriteriaId))
            {
                context.EvaluationConfigurations.Add(new EvaluationConfiguration
                {
                    PeriodId = periodQ1.PeriodId,
                    CriteriaId = criteria2.CriteriaId,
                    Weight = 30, // 30%
                    Policy = "Code review pass rate >= 90%",
                    CreatedAt = DateTime.Now
                });
            }

            if (criteria3 != null && !context.EvaluationConfigurations.Any(ec => ec.PeriodId == periodQ1.PeriodId && ec.CriteriaId == criteria3.CriteriaId))
            {
                context.EvaluationConfigurations.Add(new EvaluationConfiguration
                {
                    PeriodId = periodQ1.PeriodId,
                    CriteriaId = criteria3.CriteriaId,
                    Weight = 20, // 20%
                    Policy = "Thường xuyên hỗ trợ và chia sẻ kiến thức với đồng nghiệp",
                    CreatedAt = DateTime.Now
                });
            }

            if (criteria4 != null && !context.EvaluationConfigurations.Any(ec => ec.PeriodId == periodQ1.PeriodId && ec.CriteriaId == criteria4.CriteriaId))
            {
                context.EvaluationConfigurations.Add(new EvaluationConfiguration
                {
                    PeriodId = periodQ1.PeriodId,
                    CriteriaId = criteria4.CriteriaId,
                    Weight = 10, // 10%
                    Policy = "Đề xuất ít nhất 1 cải tiến có giá trị trong quý",
                    CreatedAt = DateTime.Now
                });
            }
        }

        context.SaveChanges();

        // ===============================
        // 15. EVALUATION ASSIGNMENTS
        // ===============================
        if (periodQ1 != null)
        {
            // Assignment cho EMP01 - Đã hoàn thành
            if (!context.EvaluationAssignments.Any(ea => ea.PeriodId == periodQ1.PeriodId && ea.EmployeeId == "EMP01"))
            {
                var assignment1 = new EvaluationAssignment
                {
                    PeriodId = periodQ1.PeriodId,
                    ManagerId = "MGR01",
                    EmployeeId = "EMP01",
                    Status = "Completed",
                    CreatedAt = DateTime.Now.AddDays(-10),
                    UpdatedAt = DateTime.Now.AddDays(-2)
                };
                context.EvaluationAssignments.Add(assignment1);
                context.SaveChanges();

                var criteria1 = context.EvaluationCriteria.FirstOrDefault(c => c.CriteriaName == "Hoàn thành công việc");
                var criteria2 = context.EvaluationCriteria.FirstOrDefault(c => c.CriteriaName == "Chất lượng code");
                var criteria3 = context.EvaluationCriteria.FirstOrDefault(c => c.CriteriaName == "Làm việc nhóm");
                var criteria4 = context.EvaluationCriteria.FirstOrDefault(c => c.CriteriaName == "Sáng tạo và cải tiến");

                // Evaluation Details
                if (criteria1 != null)
                {
                    context.EvaluationDetails.Add(new EvaluationDetail
                    {
                        AssignmentId = assignment1.AssignmentId,
                        CriteriaId = criteria1.CriteriaId,
                        Score = 38,
                        Comment = "Hoàn thành xuất sắc các công việc được giao, đúng deadline",
                        CreatedAt = DateTime.Now.AddDays(-2),
                        UpdatedAt = DateTime.Now.AddDays(-2)
                    });
                }

                if (criteria2 != null)
                {
                    context.EvaluationDetails.Add(new EvaluationDetail
                    {
                        AssignmentId = assignment1.AssignmentId,
                        CriteriaId = criteria2.CriteriaId,
                        Score = 29,
                        Comment = "Code chất lượng cao, tuân thủ coding standards",
                        CreatedAt = DateTime.Now.AddDays(-2),
                        UpdatedAt = DateTime.Now.AddDays(-2)
                    });
                }

                if (criteria3 != null)
                {
                    context.EvaluationDetails.Add(new EvaluationDetail
                    {
                        AssignmentId = assignment1.AssignmentId,
                        CriteriaId = criteria3.CriteriaId,
                        Score = 18,
                        Comment = "Làm việc nhóm tốt, thường xuyên hỗ trợ đồng nghiệp",
                        CreatedAt = DateTime.Now.AddDays(-2),
                        UpdatedAt = DateTime.Now.AddDays(-2)
                    });
                }

                if (criteria4 != null)
                {
                    context.EvaluationDetails.Add(new EvaluationDetail
                    {
                        AssignmentId = assignment1.AssignmentId,
                        CriteriaId = criteria4.CriteriaId,
                        Score = 10,
                        Comment = "Đề xuất cải tiến quy trình deploy rất hiệu quả",
                        CreatedAt = DateTime.Now.AddDays(-2),
                        UpdatedAt = DateTime.Now.AddDays(-2)
                    });
                }

                // Evaluation Result
                context.EvaluationResults.Add(new EvaluationResult
                {
                    AssignmentId = assignment1.AssignmentId,
                    TotalScore = 95, // (38/40*40 + 29/30*30 + 18/20*20 + 10/10*10) = 95%
                    Conclusion = "Xuất sắc",
                    ManagerFeedback = "Nguyen Van An có hiệu suất làm việc rất tốt trong quý này. Tiếp tục phát huy!",
                    SubmittedAt = DateTime.Now.AddDays(-2),
                    CreatedAt = DateTime.Now.AddDays(-2),
                    UpdatedAt = DateTime.Now.AddDays(-2)
                });

                // Evaluation History
                context.EvaluationHistories.Add(new EvaluationHistory
                {
                    AssignmentId = assignment1.AssignmentId,
                    Action = "Evaluation submitted",
                    ChangedBy = "MGR01",
                    OldValue = null,
                    NewValue = "Completed - Score: 95",
                    ChangedAt = DateTime.Now.AddDays(-2)
                });
            }

            // Assignment cho EMP02 - Chưa đánh giá (Pending)
            if (!context.EvaluationAssignments.Any(ea => ea.PeriodId == periodQ1.PeriodId && ea.EmployeeId == "EMP02"))
            {
                var assignment2 = new EvaluationAssignment
                {
                    PeriodId = periodQ1.PeriodId,
                    ManagerId = "MGR01",
                    EmployeeId = "EMP02",
                    Status = "Pending",
                    CreatedAt = DateTime.Now.AddDays(-10),
                    UpdatedAt = DateTime.Now.AddDays(-10)
                };
                context.EvaluationAssignments.Add(assignment2);
            }
        }

        context.SaveChanges();
    }
}
