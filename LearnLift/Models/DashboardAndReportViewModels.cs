using LearnLift.Services;

namespace LearnLift.Models
{
    public class DashboardViewModel
    {
        public int TotalStudents { get; set; }
        public int NeedsReviewCount { get; set; }
        public int RegularMonitoringCount { get; set; }
        public double AverageMarksPercentage { get; set; }
        public double AverageAttendancePercentage { get; set; }
        public double MarksThreshold { get; set; }
        public double AttendanceThreshold { get; set; }

        public List<SubjectAverageViewRow> SubjectAverages { get; set; } = new List<SubjectAverageViewRow>();
        public List<StudentPerformanceViewRow> NeedsReviewPreview { get; set; } = new List<StudentPerformanceViewRow>();
        public List<RemedialPlan> ActivePlans { get; set; } = new List<RemedialPlan>();
    }

    public class ClassReportViewModel
    {
        public string SelectedClass { get; set; } = "All Classes";
        public List<string> AvailableClasses { get; set; } = new List<string>();
        public List<StudentPerformanceViewRow> Rows { get; set; } = new List<StudentPerformanceViewRow>();
        public double ClassAverageMarks { get; set; }
        public double ClassAverageAttendance { get; set; }
        public int ReviewCount { get; set; }
    }

    public class ImportRowResult
    {
        public int LineNumber { get; set; }
        public string RawLine { get; set; } = string.Empty;
        public bool Accepted { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class MarksImportViewModel
    {
        public bool HasResult { get; set; }
        public int TotalRows { get; set; }
        public int RowsImported { get; set; }
        public int RowsRejected { get; set; }
        public string? LogFilePath { get; set; }
        public List<ImportRowResult> Details { get; set; } = new List<ImportRowResult>();
    }
}
