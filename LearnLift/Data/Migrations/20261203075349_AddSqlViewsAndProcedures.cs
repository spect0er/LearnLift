using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LearnLift.Data.Migrations
{
    // Unit V: SQL Server Views and Stored Procedures added via EF Core migrationBuilder.Sql
    public partial class AddSqlViewsAndProcedures : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE OR ALTER VIEW dbo.vw_StudentPerformance
AS
SELECT
    s.Id AS StudentId,
    s.RollNo,
    s.FullName,
    s.ClassName,
    s.Section,
    CAST(COALESCE(m.AvgMarksPct, 0.0) AS FLOAT) AS AverageMarksPercentage,
    CAST(COALESCE(a.AttendancePct, 0.0) AS FLOAT) AS AttendancePercentage,
    CASE
        WHEN (m.AvgMarksPct IS NOT NULL AND m.AvgMarksPct < COALESCE(r.MarksThreshold, 40.0))
          OR (a.AttendancePct IS NOT NULL AND a.AttendancePct < COALESCE(r.AttendanceThreshold, 75.0))
        THEN 'Needs Teacher Review'
        ELSE 'Regular Monitoring'
    END AS PerformanceStatus
FROM dbo.Students s
LEFT JOIN (
    SELECT
        StudentId,
        CASE
            WHEN SUM(MaxMarks) > 0 THEN (SUM(MarksObtained) * 100.0 / SUM(MaxMarks))
            ELSE 0.0
        END AS AvgMarksPct
    FROM dbo.Assessments
    GROUP BY StudentId
) m ON s.Id = m.StudentId
LEFT JOIN (
    SELECT
        StudentId,
        CASE
            WHEN COUNT(*) > 0 THEN (SUM(CASE WHEN IsPresent = 1 THEN 1 ELSE 0 END) * 100.0 / COUNT(*))
            ELSE 0.0
        END AS AttendancePct
    FROM dbo.Attendances
    GROUP BY StudentId
) a ON s.Id = a.StudentId
OUTER APPLY (
    SELECT TOP 1 MarksThreshold, AttendanceThreshold
    FROM dbo.RuleSettings
    ORDER BY Id DESC
) r;
");

            migrationBuilder.Sql(@"
CREATE OR ALTER VIEW dbo.vw_SubjectAverage
AS
SELECT
    sub.Id AS SubjectId,
    sub.Code AS SubjectCode,
    sub.Name AS SubjectName,
    sub.Semester,
    COALESCE(m.AssessmentCount, 0) AS AssessmentCount,
    CAST(COALESCE(m.AvgMarksPct, 0.0) AS FLOAT) AS AverageMarksPercentage,
    CAST(COALESCE(a.AttendancePct, 0.0) AS FLOAT) AS AttendancePercentage
FROM dbo.Subjects sub
LEFT JOIN (
    SELECT
        SubjectId,
        COUNT(*) AS AssessmentCount,
        CASE
            WHEN SUM(MaxMarks) > 0 THEN (SUM(MarksObtained) * 100.0 / SUM(MaxMarks))
            ELSE 0.0
        END AS AvgMarksPct
    FROM dbo.Assessments
    GROUP BY SubjectId
) m ON sub.Id = m.SubjectId
LEFT JOIN (
    SELECT
        SubjectId,
        CASE
            WHEN COUNT(*) > 0 THEN (SUM(CASE WHEN IsPresent = 1 THEN 1 ELSE 0 END) * 100.0 / COUNT(*))
            ELSE 0.0
        END AS AttendancePct
    FROM dbo.Attendances
    GROUP BY SubjectId
) a ON sub.Id = a.SubjectId;
");

            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE dbo.sp_GetStudentsNeedingReview
    @MarksThreshold FLOAT,
    @AttendanceThreshold FLOAT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        s.Id AS StudentId,
        s.RollNo,
        s.FullName,
        s.ClassName,
        s.Section,
        CAST(COALESCE(m.AvgMarksPct, 0.0) AS FLOAT) AS AverageMarksPercentage,
        CAST(COALESCE(a.AttendancePct, 0.0) AS FLOAT) AS AttendancePercentage,
        CAST('Needs Teacher Review' AS NVARCHAR(50)) AS PerformanceStatus
    FROM dbo.Students s
    LEFT JOIN (
        SELECT
            StudentId,
            CASE
                WHEN SUM(MaxMarks) > 0 THEN (SUM(MarksObtained) * 100.0 / SUM(MaxMarks))
                ELSE 0.0
            END AS AvgMarksPct
        FROM dbo.Assessments
        GROUP BY StudentId
    ) m ON s.Id = m.StudentId
    LEFT JOIN (
        SELECT
            StudentId,
            CASE
                WHEN COUNT(*) > 0 THEN (SUM(CASE WHEN IsPresent = 1 THEN 1 ELSE 0 END) * 100.0 / COUNT(*))
                ELSE 0.0
            END AS AttendancePct
        FROM dbo.Attendances
        GROUP BY StudentId
    ) a ON s.Id = a.StudentId
    WHERE (m.AvgMarksPct IS NOT NULL AND m.AvgMarksPct < @MarksThreshold)
       OR (a.AttendancePct IS NOT NULL AND a.AttendancePct < @AttendanceThreshold)
    ORDER BY AverageMarksPercentage ASC, AttendancePercentage ASC;
END;
");

            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE dbo.sp_AddAssessment
    @StudentId INT,
    @SubjectId INT,
    @AssessmentType NVARCHAR(30),
    @MarksObtained FLOAT,
    @MaxMarks FLOAT,
    @AssessmentDate DATETIME2,
    @Remarks NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @MaxMarks <= 0
    BEGIN
        THROW 50001, 'Maximum marks must be greater than zero.', 1;
    END

    IF @MarksObtained < 0 OR @MarksObtained > @MaxMarks
    BEGIN
        THROW 50002, 'Marks obtained must be between 0 and maximum marks.', 1;
    END

    INSERT INTO dbo.Assessments (StudentId, SubjectId, AssessmentType, MarksObtained, MaxMarks, AssessmentDate, Remarks)
    VALUES (@StudentId, @SubjectId, @AssessmentType, @MarksObtained, @MaxMarks, @AssessmentDate, @Remarks);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewAssessmentId;
END;
");

            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE dbo.sp_GetStudentProgress
    @StudentId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.Id AS AssessmentId,
        sub.Name AS SubjectName,
        a.AssessmentType,
        CAST(a.MarksObtained AS FLOAT) AS MarksObtained,
        CAST(a.MaxMarks AS FLOAT) AS MaxMarks,
        CAST(CASE WHEN a.MaxMarks > 0 THEN (a.MarksObtained * 100.0 / a.MaxMarks) ELSE 0.0 END AS FLOAT) AS Percentage,
        a.AssessmentDate
    FROM dbo.Assessments a
    INNER JOIN dbo.Subjects sub ON a.SubjectId = sub.Id
    WHERE a.StudentId = @StudentId
    ORDER BY a.AssessmentDate ASC, a.Id ASC;
END;
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_GetStudentProgress;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_AddAssessment;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_GetStudentsNeedingReview;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_SubjectAverage;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_StudentPerformance;");
        }
    }
}
