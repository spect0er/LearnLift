namespace LearnLift.Services
{
    // Unit II & IV: Rule-based Remedial Activity Recommender using string methods and conditional logic
    public class PlanRecommender : IPlanRecommender
    {
        public List<string> SuggestActivities(
            double marksPercentage,
            double attendancePercentage,
            double marksThreshold,
            double attendanceThreshold)
        {
            var suggestions = new List<string>();

            if (marksPercentage < 30.0)
            {
                suggestions.Add("Extra Teaching Session");
                suggestions.Add("Revision Notes");
            }
            else if (marksPercentage < marksThreshold)
            {
                suggestions.Add("Practice Questions");
            }

            if (attendancePercentage < attendanceThreshold)
            {
                if (!suggestions.Contains("Extra Teaching Session"))
                {
                    suggestions.Add("Extra Teaching Session");
                }
            }

            if (suggestions.Count == 0)
            {
                suggestions.Add("Revision Notes");
            }

            return suggestions;
        }

        public string FormatPlanSummary(string studentName, string subjectName, List<string> activities)
        {
            string cleanStudent = studentName.Trim();
            string cleanSubject = subjectName.Trim();
            string activityList = activities.Count > 0
                ? string.Join(", ", activities)
                : "Guided Teacher Check-in";

            return $"Remedial Support Plan for {cleanStudent} ({cleanSubject}): {activityList}.";
        }
    }
}
