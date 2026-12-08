-- Unit V: SQL Server DML, Joins, Clauses, Operators, and Constraints Demo

-- 1. SELECT with WHERE and ORDER BY
SELECT Id, RollNo, FullName, ClassName, Section
FROM dbo.Students
WHERE ClassName = 'BCA Sem 5' AND Section = 'A'
ORDER BY RollNo ASC;

-- 2. INNER JOIN: Student marks with Subject details
SELECT
    s.RollNo,
    s.FullName,
    sub.Code AS SubjectCode,
    sub.Name AS SubjectName,
    a.AssessmentType,
    a.MarksObtained,
    a.MaxMarks,
    ROUND((a.MarksObtained * 100.0 / a.MaxMarks), 2) AS Percentage
FROM dbo.Assessments a
INNER JOIN dbo.Students s ON a.StudentId = s.Id
INNER JOIN dbo.Subjects sub ON a.SubjectId = sub.Id
WHERE a.AssessmentDate >= DATEADD(MONTH, -4, GETDATE())
ORDER BY s.RollNo, a.AssessmentDate;

-- 3. LEFT JOIN with GROUP BY and HAVING: Find students with average marks below 40%
SELECT
    s.Id,
    s.RollNo,
    s.FullName,
    COUNT(a.Id) AS TotalAssessments,
    COALESCE(ROUND(SUM(a.MarksObtained) * 100.0 / NULLIF(SUM(a.MaxMarks), 0), 2), 0) AS AveragePercentage
FROM dbo.Students s
LEFT JOIN dbo.Assessments a ON s.Id = a.StudentId
GROUP BY s.Id, s.RollNo, s.FullName
HAVING SUM(a.MaxMarks) > 0
   AND (SUM(a.MarksObtained) * 100.0 / SUM(a.MaxMarks)) < 40.0
ORDER BY AveragePercentage ASC;

-- 4. INSERT example (DML)
INSERT INTO dbo.Subjects (Code, Name, Semester, Description)
VALUES ('CS599', 'Cloud Fundamentals Demo', 'BCA Sem 5', 'Temporary demo row for DML script');

-- 5. UPDATE example (DML)
UPDATE dbo.Subjects
SET Description = 'Updated demo description'
WHERE Code = 'CS599';

-- 6. DELETE example (DML)
DELETE FROM dbo.Subjects
WHERE Code = 'CS599';

-- 7. Querying the Views and Stored Procedures
SELECT * FROM dbo.vw_StudentPerformance ORDER BY AverageMarksPercentage ASC;
SELECT * FROM dbo.vw_SubjectAverage ORDER BY SubjectCode ASC;

EXEC dbo.sp_GetStudentsNeedingReview @MarksThreshold = 40.0, @AttendanceThreshold = 75.0;
EXEC dbo.sp_GetStudentProgress @StudentId = 1;
