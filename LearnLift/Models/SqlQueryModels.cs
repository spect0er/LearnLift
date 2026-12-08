namespace LearnLift.Models
{
    // Unit V: Keyless model mapped to SQL Server View vw_StudentPerformance
    public class StudentPerformanceViewRow
    {
        public int StudentId { get; set; }
        public string RollNo { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public string Section { get; set; } = string.Empty;
        public double AverageMarksPercentage { get; set; }
        public double AttendancePercentage { get; set; }
        public string PerformanceStatus { get; set; } = string.Empty;
    }

    // Unit V: Keyless model mapped to SQL Server View vw_SubjectAverage
    public class SubjectAverageViewRow
    {
        public int SubjectId { get; set; }
        public string SubjectCode { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public string Semester { get; set; } = string.Empty;
        public int AssessmentCount { get; set; }
        public double AverageMarksPercentage { get; set; }
        public double AttendancePercentage { get; set; }
    }

    // Unit V: Keyless model returned by Stored Procedure sp_GetStudentProgress
    public class StudentProgressRow
    {
        public int AssessmentId { get; set; }
        public string SubjectName { get; set; } = string.Empty;
        public string AssessmentType { get; set; } = string.Empty;
        public double MarksObtained { get; set; }
        public double MaxMarks { get; set; }
        public double Percentage { get; set; }
        public DateTime AssessmentDate { get; set; }
    }
}
