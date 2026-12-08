-- Unit V: SQL Server Views using JOINs and GROUP BY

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
GO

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
GO
