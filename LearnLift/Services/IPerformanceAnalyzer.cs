namespace LearnLift.Services
{
    // Unit IV: Interface for Dependency Injection
    public interface IPerformanceAnalyzer
    {
        StudentAnalysisResult? AnalyzeStudent(int studentId);
        List<StudentAnalysisResult> GetStudentsNeedingReview();
        List<StudentAnalysisResult> GetRankedStudents(string? classFilter = null);
    }

    public interface IPlanRecommender
    {
        List<string> SuggestActivities(double marksPercentage, double attendancePercentage, double marksThreshold, double attendanceThreshold);
        string FormatPlanSummary(string studentName, string subjectName, List<string> activities);
    }
}
