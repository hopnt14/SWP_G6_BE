using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SWP.DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Evaluation_Criteria",
                columns: table => new
                {
                    CriteriaID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CriteriaName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaxScore = table.Column<double>(type: "float", nullable: false, defaultValue: 10.0),
                    IsActive = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Evaluati__FE6ADB2DB93AFD41", x => x.CriteriaID);
                });

            migrationBuilder.CreateTable(
                name: "Leave_Types",
                columns: table => new
                {
                    LeaveTypeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsPaid = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Leave_Ty__43BE8FF4058CE4CE", x => x.LeaveTypeID);
                });

            migrationBuilder.CreateTable(
                name: "Payroll_Periods",
                columns: table => new
                {
                    PeriodID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PeriodName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: true),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Payroll___E521BB36E3439EE6", x => x.PeriodID);
                });

            migrationBuilder.CreateTable(
                name: "Ref_Shifts",
                columns: table => new
                {
                    ShiftID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    ShiftName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    StandardHours = table.Column<double>(type: "float", nullable: false),
                    IsOvernight = table.Column<bool>(type: "bit", nullable: true, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Ref_Shif__C0A838E1E0F9F840", x => x.ShiftID);
                });

            migrationBuilder.CreateTable(
                name: "Salary_Policies",
                columns: table => new
                {
                    PolicyID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    BaseSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    OTRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PenaltyRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Salary_P__2E1339440F713A2D", x => x.PolicyID);
                });

            migrationBuilder.CreateTable(
                name: "Applications",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    job_id = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    total_score = table.Column<double>(type: "float", nullable: true),
                    status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    applied_at = table.Column<DateTime>(type: "datetime", nullable: true),
                    cv_file_url = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Applicat__3213E83FF5A0C5F9", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Interviews",
                columns: table => new
                {
                    id = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    application_id = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    scheduled_at = table.Column<DateTime>(type: "datetime", nullable: true),
                    location = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    is_reminder_sent = table.Column<bool>(type: "bit", nullable: true),
                    status = table.Column<bool>(type: "bit", nullable: true),
                    final_decision = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Intervie__3213E83F169E1D68", x => x.id);
                    table.ForeignKey(
                        name: "FK_Interviews_Applications",
                        column: x => x.application_id,
                        principalTable: "Applications",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Screening_Details",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    application_id = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    criteria_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    score = table.Column<int>(type: "int", nullable: true),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Screenin__3213E83F3B557A00", x => x.id);
                    table.ForeignKey(
                        name: "FK_Screening_Applications",
                        column: x => x.application_id,
                        principalTable: "Applications",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Attendance_Logs",
                columns: table => new
                {
                    LogID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    CheckTime = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Attendan__5E5499A84326BC78", x => x.LogID);
                });

            migrationBuilder.CreateTable(
                name: "Attendance_Summaries",
                columns: table => new
                {
                    SummaryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    PeriodID = table.Column<int>(type: "int", nullable: true),
                    TotalWorkingDays = table.Column<int>(type: "int", nullable: true),
                    TotalWorkingHours = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    TotalOTHours = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    LateMinutes = table.Column<int>(type: "int", nullable: true),
                    AbsentDays = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Attendan__DAB10E0F22702364", x => x.SummaryID);
                    table.ForeignKey(
                        name: "FK_AttendanceSummaries_PayrollPeriods",
                        column: x => x.PeriodID,
                        principalTable: "Payroll_Periods",
                        principalColumn: "PeriodID");
                });

            migrationBuilder.CreateTable(
                name: "Benefit_Assignments",
                columns: table => new
                {
                    BenefitAssignmentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    BenefitName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BenefitType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Benefit___93FACA38E08F6E7A", x => x.BenefitAssignmentID);
                });

            migrationBuilder.CreateTable(
                name: "Daily_Timesheets",
                columns: table => new
                {
                    TimesheetID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    ScheduleID = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    RealCheckIn = table.Column<DateTime>(type: "datetime", nullable: true),
                    RealCheckOut = table.Column<DateTime>(type: "datetime", nullable: true),
                    WorkingHours = table.Column<double>(type: "float", nullable: true, defaultValue: 0.0),
                    ActualOTHours = table.Column<double>(type: "float", nullable: true, defaultValue: 0.0),
                    LateMinutes = table.Column<int>(type: "int", nullable: true, defaultValue: 0),
                    EarlyLeaveMinutes = table.Column<int>(type: "int", nullable: true, defaultValue: 0),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Scheduled")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Daily_Ti__848CBECD2C32DA0B", x => x.TimesheetID);
                });

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    DepartmentID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    DepartmentName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ManagerID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Departme__B2079BCDDCE239A5", x => x.DepartmentID);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DepartmentID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    HireDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Active")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Users__1788CCAC84F7538C", x => x.UserID);
                    table.ForeignKey(
                        name: "FK_Users_Departments",
                        column: x => x.DepartmentID,
                        principalTable: "Departments",
                        principalColumn: "DepartmentID");
                });

            migrationBuilder.CreateTable(
                name: "Employment_Contracts",
                columns: table => new
                {
                    ContractID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    ContractType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: true),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    SalaryType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SalaryRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ContractStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Employme__C90D3409E0173239", x => x.ContractID);
                    table.ForeignKey(
                        name: "FK_Contracts_Users",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "Evaluation_Periods",
                columns: table => new
                {
                    PeriodID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PeriodName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Draft"),
                    CreatedBy = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Evaluati__E521BB36DA4E43D8", x => x.PeriodID);
                    table.ForeignKey(
                        name: "FK_Evaluation_Periods_Users",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "Interview_Panel",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    user_id = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    interview_id = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    feedback = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Intervie__3213E83F908DC30E", x => x.id);
                    table.ForeignKey(
                        name: "FK_InterviewPanel_Interviews",
                        column: x => x.interview_id,
                        principalTable: "Interviews",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_InterviewPanel_Users",
                        column: x => x.user_id,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "KPI_Evaluations",
                columns: table => new
                {
                    EvaluationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    PeriodID = table.Column<int>(type: "int", nullable: true),
                    TotalScore = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BonusAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EvaluatedBy = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__KPI_Eval__36AE68D34F477873", x => x.EvaluationID);
                    table.ForeignKey(
                        name: "FK_KPI_EvaluatedBy",
                        column: x => x.EvaluatedBy,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_KPI_Periods",
                        column: x => x.PeriodID,
                        principalTable: "Payroll_Periods",
                        principalColumn: "PeriodID");
                    table.ForeignKey(
                        name: "FK_KPI_Users",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "Leave_Balances",
                columns: table => new
                {
                    UserID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    LeaveTypeID = table.Column<int>(type: "int", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    RemainingDays = table.Column<double>(type: "float", nullable: true, defaultValue: 0.0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Leave_Ba__17679933EC561E15", x => new { x.UserID, x.LeaveTypeID, x.Year });
                    table.ForeignKey(
                        name: "FK_LeaveBalances_LeaveTypes",
                        column: x => x.LeaveTypeID,
                        principalTable: "Leave_Types",
                        principalColumn: "LeaveTypeID");
                    table.ForeignKey(
                        name: "FK_LeaveBalances_Users",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "Leave_Requests",
                columns: table => new
                {
                    RequestID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    LeaveTypeID = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Pending"),
                    ManagerComment = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Leave_Re__33A8519AB54E4992", x => x.RequestID);
                    table.ForeignKey(
                        name: "FK_LeaveRequests_LeaveTypes",
                        column: x => x.LeaveTypeID,
                        principalTable: "Leave_Types",
                        principalColumn: "LeaveTypeID");
                    table.ForeignKey(
                        name: "FK_LeaveRequests_Users",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "Payrolls",
                columns: table => new
                {
                    PayrollID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    PeriodID = table.Column<int>(type: "int", nullable: true),
                    BaseSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    OTAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BonusAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PenaltyAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    NetSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CalculatedBy = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    PaidAt = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Payrolls__99DFC6920CD16D8D", x => x.PayrollID);
                    table.ForeignKey(
                        name: "FK_Payrolls_CalculatedBy",
                        column: x => x.CalculatedBy,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_Payrolls_Periods",
                        column: x => x.PeriodID,
                        principalTable: "Payroll_Periods",
                        principalColumn: "PeriodID");
                    table.ForeignKey(
                        name: "FK_Payrolls_Users",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "Recruitment_Requests",
                columns: table => new
                {
                    id = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    UserID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Recruitm__3213E83F2F7DD877", x => x.id);
                    table.ForeignKey(
                        name: "FK_Recruitment_Users",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "Shift_Requests",
                columns: table => new
                {
                    RequestID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    ShiftID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, defaultValue: "Pending"),
                    ApprovedBy = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Shift_Re__33A8519A793D2DF5", x => x.RequestID);
                    table.ForeignKey(
                        name: "FK_ShiftRequests_ApprovedBy",
                        column: x => x.ApprovedBy,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_ShiftRequests_RefShifts",
                        column: x => x.ShiftID,
                        principalTable: "Ref_Shifts",
                        principalColumn: "ShiftID");
                    table.ForeignKey(
                        name: "FK_ShiftRequests_Users",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "Work_Schedules",
                columns: table => new
                {
                    ScheduleID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    ShiftID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    RequestOTHours = table.Column<double>(type: "float", nullable: false),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    AssignedBy = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Work_Sch__9C8A5B69ED837A6E", x => x.ScheduleID);
                    table.ForeignKey(
                        name: "FK_WorkSchedules_AssignedBy",
                        column: x => x.AssignedBy,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_WorkSchedules_RefShifts",
                        column: x => x.ShiftID,
                        principalTable: "Ref_Shifts",
                        principalColumn: "ShiftID");
                    table.ForeignKey(
                        name: "FK_WorkSchedules_Users",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "Evaluation_Assignments",
                columns: table => new
                {
                    AssignmentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PeriodID = table.Column<int>(type: "int", nullable: false),
                    ManagerID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    EmployeeID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Open"),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Evaluati__32499E57EDE8568A", x => x.AssignmentID);
                    table.ForeignKey(
                        name: "FK_EvalAssignments_Employee",
                        column: x => x.EmployeeID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_EvalAssignments_Manager",
                        column: x => x.ManagerID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_EvalAssignments_Periods",
                        column: x => x.PeriodID,
                        principalTable: "Evaluation_Periods",
                        principalColumn: "PeriodID");
                });

            migrationBuilder.CreateTable(
                name: "Evaluation_Configurations",
                columns: table => new
                {
                    ConfigID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PeriodID = table.Column<int>(type: "int", nullable: false),
                    CriteriaID = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<double>(type: "float", nullable: false),
                    Policy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Evaluati__C3BC333C7B56A231", x => x.ConfigID);
                    table.ForeignKey(
                        name: "FK_EvalConfigurations_Criteria",
                        column: x => x.CriteriaID,
                        principalTable: "Evaluation_Criteria",
                        principalColumn: "CriteriaID");
                    table.ForeignKey(
                        name: "FK_EvalConfigurations_Periods",
                        column: x => x.PeriodID,
                        principalTable: "Evaluation_Periods",
                        principalColumn: "PeriodID");
                });

            migrationBuilder.CreateTable(
                name: "Payroll_Items",
                columns: table => new
                {
                    ItemID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PayrollID = table.Column<int>(type: "int", nullable: true),
                    ItemType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Payroll___727E83EB34AC8DF4", x => x.ItemID);
                    table.ForeignKey(
                        name: "FK_PayrollItems_Payrolls",
                        column: x => x.PayrollID,
                        principalTable: "Payrolls",
                        principalColumn: "PayrollID");
                });

            migrationBuilder.CreateTable(
                name: "Payslips",
                columns: table => new
                {
                    PayslipID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PayrollID = table.Column<int>(type: "int", nullable: true),
                    FileURL = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    GeneratedAt = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Payslips__6EDC71423364C3B3", x => x.PayslipID);
                    table.ForeignKey(
                        name: "FK_Payslips_Payrolls",
                        column: x => x.PayrollID,
                        principalTable: "Payrolls",
                        principalColumn: "PayrollID");
                });

            migrationBuilder.CreateTable(
                name: "Job_Postings",
                columns: table => new
                {
                    id = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    requirements = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    salary_range = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    published_at = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    request_id = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Job_Post__3213E83FCB5B81C2", x => x.id);
                    table.ForeignKey(
                        name: "FK_JobPostings_Request",
                        column: x => x.request_id,
                        principalTable: "Recruitment_Requests",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Evaluation_Comments",
                columns: table => new
                {
                    CommentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssignmentID = table.Column<int>(type: "int", nullable: false),
                    UserID = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    CommentText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsVisibleToEmployee = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Evaluati__C3B4DFAA0BCB3286", x => x.CommentID);
                    table.ForeignKey(
                        name: "FK_EvalComments_Assignments",
                        column: x => x.AssignmentID,
                        principalTable: "Evaluation_Assignments",
                        principalColumn: "AssignmentID");
                    table.ForeignKey(
                        name: "FK_EvalComments_Users",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "Evaluation_Details",
                columns: table => new
                {
                    DetailID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssignmentID = table.Column<int>(type: "int", nullable: false),
                    CriteriaID = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<double>(type: "float", nullable: true),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Evaluati__135C314D372D91C7", x => x.DetailID);
                    table.ForeignKey(
                        name: "FK_EvalDetails_Assignments",
                        column: x => x.AssignmentID,
                        principalTable: "Evaluation_Assignments",
                        principalColumn: "AssignmentID");
                    table.ForeignKey(
                        name: "FK_EvalDetails_Criteria",
                        column: x => x.CriteriaID,
                        principalTable: "Evaluation_Criteria",
                        principalColumn: "CriteriaID");
                });

            migrationBuilder.CreateTable(
                name: "Evaluation_History",
                columns: table => new
                {
                    HistoryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssignmentID = table.Column<int>(type: "int", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ChangedBy = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    OldValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NewValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Evaluati__4D7B4ADD00E165B0", x => x.HistoryID);
                    table.ForeignKey(
                        name: "FK_EvalHistory_Assignments",
                        column: x => x.AssignmentID,
                        principalTable: "Evaluation_Assignments",
                        principalColumn: "AssignmentID");
                    table.ForeignKey(
                        name: "FK_EvalHistory_Users",
                        column: x => x.ChangedBy,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "Evaluation_Results",
                columns: table => new
                {
                    ResultID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssignmentID = table.Column<int>(type: "int", nullable: false),
                    TotalScore = table.Column<double>(type: "float", nullable: true),
                    Conclusion = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    ManagerFeedback = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubmittedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    ClosedAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Evaluati__976902287574590C", x => x.ResultID);
                    table.ForeignKey(
                        name: "FK_EvalResults_Assignments",
                        column: x => x.AssignmentID,
                        principalTable: "Evaluation_Assignments",
                        principalColumn: "AssignmentID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Applications_job_id",
                table: "Applications",
                column: "job_id");

            migrationBuilder.CreateIndex(
                name: "IX_Attendance_Logs_UserID",
                table: "Attendance_Logs",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Attendance_Summaries_PeriodID",
                table: "Attendance_Summaries",
                column: "PeriodID");

            migrationBuilder.CreateIndex(
                name: "IX_Attendance_Summaries_UserID",
                table: "Attendance_Summaries",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Benefit_Assignments_UserID",
                table: "Benefit_Assignments",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Daily_Timesheets_ScheduleID",
                table: "Daily_Timesheets",
                column: "ScheduleID");

            migrationBuilder.CreateIndex(
                name: "IX_Daily_Timesheets_UserID",
                table: "Daily_Timesheets",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Departments_ManagerID",
                table: "Departments",
                column: "ManagerID");

            migrationBuilder.CreateIndex(
                name: "IX_Employment_Contracts_UserID",
                table: "Employment_Contracts",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluation_Assignments_EmployeeID",
                table: "Evaluation_Assignments",
                column: "EmployeeID");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluation_Assignments_ManagerID",
                table: "Evaluation_Assignments",
                column: "ManagerID");

            migrationBuilder.CreateIndex(
                name: "UQ_EvalAssignment_UniqueEval",
                table: "Evaluation_Assignments",
                columns: new[] { "PeriodID", "ManagerID", "EmployeeID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Evaluation_Comments_AssignmentID",
                table: "Evaluation_Comments",
                column: "AssignmentID");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluation_Comments_UserID",
                table: "Evaluation_Comments",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluation_Configurations_CriteriaID",
                table: "Evaluation_Configurations",
                column: "CriteriaID");

            migrationBuilder.CreateIndex(
                name: "UQ_EvalConfig_PeriodCriteria",
                table: "Evaluation_Configurations",
                columns: new[] { "PeriodID", "CriteriaID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Evaluation_Details_CriteriaID",
                table: "Evaluation_Details",
                column: "CriteriaID");

            migrationBuilder.CreateIndex(
                name: "UQ_EvalDetail_AssignmentCriteria",
                table: "Evaluation_Details",
                columns: new[] { "AssignmentID", "CriteriaID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Evaluation_History_AssignmentID",
                table: "Evaluation_History",
                column: "AssignmentID");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluation_History_ChangedBy",
                table: "Evaluation_History",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluation_Periods_CreatedBy",
                table: "Evaluation_Periods",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "UQ__Evaluati__32499E56C6370D80",
                table: "Evaluation_Results",
                column: "AssignmentID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Interview_Panel_interview_id",
                table: "Interview_Panel",
                column: "interview_id");

            migrationBuilder.CreateIndex(
                name: "IX_Interview_Panel_user_id",
                table: "Interview_Panel",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_Interviews_application_id",
                table: "Interviews",
                column: "application_id");

            migrationBuilder.CreateIndex(
                name: "IX_Job_Postings_request_id",
                table: "Job_Postings",
                column: "request_id");

            migrationBuilder.CreateIndex(
                name: "IX_KPI_Evaluations_EvaluatedBy",
                table: "KPI_Evaluations",
                column: "EvaluatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_KPI_Evaluations_PeriodID",
                table: "KPI_Evaluations",
                column: "PeriodID");

            migrationBuilder.CreateIndex(
                name: "IX_KPI_Evaluations_UserID",
                table: "KPI_Evaluations",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Leave_Balances_LeaveTypeID",
                table: "Leave_Balances",
                column: "LeaveTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_Leave_Requests_LeaveTypeID",
                table: "Leave_Requests",
                column: "LeaveTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_Leave_Requests_UserID",
                table: "Leave_Requests",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Payroll_Items_PayrollID",
                table: "Payroll_Items",
                column: "PayrollID");

            migrationBuilder.CreateIndex(
                name: "IX_Payrolls_CalculatedBy",
                table: "Payrolls",
                column: "CalculatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Payrolls_PeriodID",
                table: "Payrolls",
                column: "PeriodID");

            migrationBuilder.CreateIndex(
                name: "IX_Payrolls_UserID",
                table: "Payrolls",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Payslips_PayrollID",
                table: "Payslips",
                column: "PayrollID");

            migrationBuilder.CreateIndex(
                name: "IX_Recruitment_Requests_UserID",
                table: "Recruitment_Requests",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Screening_Details_application_id",
                table: "Screening_Details",
                column: "application_id");

            migrationBuilder.CreateIndex(
                name: "IX_Shift_Requests_ApprovedBy",
                table: "Shift_Requests",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Shift_Requests_ShiftID",
                table: "Shift_Requests",
                column: "ShiftID");

            migrationBuilder.CreateIndex(
                name: "IX_Shift_Requests_UserID",
                table: "Shift_Requests",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Users_DepartmentID",
                table: "Users",
                column: "DepartmentID");

            migrationBuilder.CreateIndex(
                name: "UQ_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Work_Schedules_AssignedBy",
                table: "Work_Schedules",
                column: "AssignedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Work_Schedules_ShiftID",
                table: "Work_Schedules",
                column: "ShiftID");

            migrationBuilder.CreateIndex(
                name: "UQ_WorkSchedule_UserDate",
                table: "Work_Schedules",
                columns: new[] { "UserID", "Date" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Applications_Job",
                table: "Applications",
                column: "job_id",
                principalTable: "Job_Postings",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceLogs_Users",
                table: "Attendance_Logs",
                column: "UserID",
                principalTable: "Users",
                principalColumn: "UserID");

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceSummaries_Users",
                table: "Attendance_Summaries",
                column: "UserID",
                principalTable: "Users",
                principalColumn: "UserID");

            migrationBuilder.AddForeignKey(
                name: "FK_Benefit_Users",
                table: "Benefit_Assignments",
                column: "UserID",
                principalTable: "Users",
                principalColumn: "UserID");

            migrationBuilder.AddForeignKey(
                name: "FK_DailyTimesheets_Users",
                table: "Daily_Timesheets",
                column: "UserID",
                principalTable: "Users",
                principalColumn: "UserID");

            migrationBuilder.AddForeignKey(
                name: "FK_DailyTimesheets_WorkSchedules",
                table: "Daily_Timesheets",
                column: "ScheduleID",
                principalTable: "Work_Schedules",
                principalColumn: "ScheduleID");

            migrationBuilder.AddForeignKey(
                name: "FK_Departments_Manager",
                table: "Departments",
                column: "ManagerID",
                principalTable: "Users",
                principalColumn: "UserID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Departments_Manager",
                table: "Departments");

            migrationBuilder.DropTable(
                name: "Attendance_Logs");

            migrationBuilder.DropTable(
                name: "Attendance_Summaries");

            migrationBuilder.DropTable(
                name: "Benefit_Assignments");

            migrationBuilder.DropTable(
                name: "Daily_Timesheets");

            migrationBuilder.DropTable(
                name: "Employment_Contracts");

            migrationBuilder.DropTable(
                name: "Evaluation_Comments");

            migrationBuilder.DropTable(
                name: "Evaluation_Configurations");

            migrationBuilder.DropTable(
                name: "Evaluation_Details");

            migrationBuilder.DropTable(
                name: "Evaluation_History");

            migrationBuilder.DropTable(
                name: "Evaluation_Results");

            migrationBuilder.DropTable(
                name: "Interview_Panel");

            migrationBuilder.DropTable(
                name: "KPI_Evaluations");

            migrationBuilder.DropTable(
                name: "Leave_Balances");

            migrationBuilder.DropTable(
                name: "Leave_Requests");

            migrationBuilder.DropTable(
                name: "Payroll_Items");

            migrationBuilder.DropTable(
                name: "Payslips");

            migrationBuilder.DropTable(
                name: "Salary_Policies");

            migrationBuilder.DropTable(
                name: "Screening_Details");

            migrationBuilder.DropTable(
                name: "Shift_Requests");

            migrationBuilder.DropTable(
                name: "Work_Schedules");

            migrationBuilder.DropTable(
                name: "Evaluation_Criteria");

            migrationBuilder.DropTable(
                name: "Evaluation_Assignments");

            migrationBuilder.DropTable(
                name: "Interviews");

            migrationBuilder.DropTable(
                name: "Leave_Types");

            migrationBuilder.DropTable(
                name: "Payrolls");

            migrationBuilder.DropTable(
                name: "Ref_Shifts");

            migrationBuilder.DropTable(
                name: "Evaluation_Periods");

            migrationBuilder.DropTable(
                name: "Applications");

            migrationBuilder.DropTable(
                name: "Payroll_Periods");

            migrationBuilder.DropTable(
                name: "Job_Postings");

            migrationBuilder.DropTable(
                name: "Recruitment_Requests");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Departments");
        }
    }
}
