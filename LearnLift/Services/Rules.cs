namespace LearnLift.Services
{
    // Unit II: OOP Abstraction, Encapsulation, Inheritance, and Polymorphism
    public abstract class BaseRule
    {
        // Encapsulation: private backing fields exposed via read-only properties
        private readonly string _ruleName;
        private readonly double _threshold;

        protected BaseRule(string ruleName, double threshold)
        {
            _ruleName = ruleName;
            _threshold = threshold;
        }

        public string RuleName => _ruleName;
        public double Threshold => _threshold;

        // Abstract method overridden by derived rule classes (Polymorphism)
        public abstract RuleEvaluationResult Evaluate(StudentMetrics metrics);
    }

    // Unit II: Inheritance and Polymorphism (MarksRule extends BaseRule)
    public class MarksRule : BaseRule
    {
        public MarksRule(double marksThreshold) : base("Marks Threshold Rule", marksThreshold)
        {
        }

        public override RuleEvaluationResult Evaluate(StudentMetrics metrics)
        {
            var result = new RuleEvaluationResult { RuleName = RuleName };

            // Unit II: Exception handling (try/catch/finally)
            try
            {
                if (metrics.AssessmentCount == 0 || metrics.TotalMaxMarks <= 0)
                {
                    result.IsFlagged = false;
                    result.Reason = "No assessment records available yet.";
                    return result;
                }

                if (metrics.MarksPercentage < Threshold)
                {
                    result.IsFlagged = true;
                    result.Reason = $"Average marks ({metrics.MarksPercentage:0.0}%) are below the {Threshold:0.0}% threshold.";
                }
            }
            catch (Exception ex)
            {
                result.IsFlagged = false;
                result.Reason = $"Could not evaluate marks rule: {ex.Message}";
            }
            finally
            {
                // Ensure reason string is never null
                result.Reason ??= string.Empty;
            }

            return result;
        }
    }

    // Unit II: Inheritance and Polymorphism (AttendanceRule extends BaseRule)
    public class AttendanceRule : BaseRule
    {
        public AttendanceRule(double attendanceThreshold) : base("Attendance Threshold Rule", attendanceThreshold)
        {
        }

        public override RuleEvaluationResult Evaluate(StudentMetrics metrics)
        {
            var result = new RuleEvaluationResult { RuleName = RuleName };

            try
            {
                if (metrics.TotalAttendanceSessions <= 0)
                {
                    result.IsFlagged = false;
                    result.Reason = "No attendance sessions recorded yet.";
                    return result;
                }

                if (metrics.AttendancePercentage < Threshold)
                {
                    result.IsFlagged = true;
                    result.Reason = $"Attendance ({metrics.AttendancePercentage:0.0}%) is below the {Threshold:0.0}% threshold.";
                }
            }
            catch (Exception ex)
            {
                result.IsFlagged = false;
                result.Reason = $"Could not evaluate attendance rule: {ex.Message}";
            }
            finally
            {
                result.Reason ??= string.Empty;
            }

            return result;
        }
    }
}
