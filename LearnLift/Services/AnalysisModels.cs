namespace LearnLift.Services
{
    public class StudentMetrics
    {
        public int StudentId { get; set; }
        public double TotalObtainedMarks { get; set; }
        public double TotalMaxMarks { get; set; }
        public int AssessmentCount { get; set; }
        public double MarksPercentage { get; set; }

        public int PresentSessions { get; set; }
        public int TotalAttendanceSessions { get; set; }
        public double AttendancePercentage { get; set; }
    }

    public class RuleEvaluationResult
    {
        public string RuleName { get; set; } = string.Empty;
        public bool IsFlagged { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    public class SubjectPerformanceItem
    {
        public int SubjectId { get; set; }
        public string SubjectCode { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public double MarksPercentage { get; set; }
        public double AttendancePercentage { get; set; }
        public bool NeedsFocus { get; set; }
    }

    public class StudentAnalysisResult
    {
        public int StudentId { get; set; }
        public string RollNo { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public string Section { get; set; } = string.Empty;

        public double MarksPercentage { get; set; }
        public double AttendancePercentage { get; set; }
        public double MarksThreshold { get; set; }
        public double AttendanceThreshold { get; set; }

        public string Status { get; set; } = "Regular Monitoring";
        public bool NeedsReview { get; set; }
        public List<string> Reasons { get; set; } = new List<string>();
        public List<SubjectPerformanceItem> SubjectBreakdown { get; set; } = new List<SubjectPerformanceItem>();
        public List<SubjectPerformanceItem> FocusSubjects { get; set; } = new List<SubjectPerformanceItem>();

        public string? LatestPlanStatus { get; set; }
        public string? LatestPlanNotes { get; set; }
        public string? FriendlyWarning { get; set; }
    }
}
