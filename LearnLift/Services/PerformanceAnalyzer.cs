using Microsoft.EntityFrameworkCore;
using LearnLift.Data;
using LearnLift.Models;

namespace LearnLift.Services
{
    // Unit II & IV: Business logic service demonstrating OOP, arrays/Bubble Sort, strings, try/catch/finally, and DI
    public class PerformanceAnalyzer : IPerformanceAnalyzer
    {
        private readonly AppDbContext _context;

        public PerformanceAnalyzer(AppDbContext context)
        {
            _context = context;
        }

        public StudentAnalysisResult? AnalyzeStudent(int studentId)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == studentId);
            if (student == null)
            {
                return null;
            }

            var ruleSetting = _context.RuleSettings.OrderBy(r => r.Id).FirstOrDefault();
            double marksThreshold = ruleSetting?.MarksThreshold ?? 40.0;
            double attendanceThreshold = ruleSetting?.AttendanceThreshold ?? 75.0;

            var assessments = _context.Assessments
                .Include(a => a.Subject)
                .Where(a => a.StudentId == studentId)
                .ToList();

            var attendances = _context.Attendances
                .Include(a => a.Subject)
                .Where(a => a.StudentId == studentId)
                .ToList();

            var metrics = new StudentMetrics { StudentId = studentId };
            string? friendlyWarning = null;

            // Unit II: try/catch/finally around risky percentage divisions
            try
            {
                double totalObtained = 0;
                double totalMax = 0;
                foreach (var a in assessments)
                {
                    totalObtained += a.MarksObtained;
                    totalMax += a.MaxMarks;
                }

                metrics.AssessmentCount = assessments.Count;
                metrics.TotalObtainedMarks = totalObtained;
                metrics.TotalMaxMarks = totalMax;

                if (totalMax > 0)
                {
                    metrics.MarksPercentage = Math.Round((totalObtained / totalMax) * 100.0, 1);
                }
                else
                {
                    metrics.MarksPercentage = 0;
                    friendlyWarning = "No graded assessments found yet for this learner.";
                }

                int presentDays = 0;
                foreach (var att in attendances)
                {
                    if (att.IsPresent) presentDays++;
                }

                metrics.PresentSessions = presentDays;
                metrics.TotalAttendanceSessions = attendances.Count;

                if (attendances.Count > 0)
                {
                    metrics.AttendancePercentage = Math.Round(((double)presentDays / attendances.Count) * 100.0, 1);
                }
                else
                {
                    metrics.AttendancePercentage = 0;
                }
            }
            catch (DivideByZeroException)
            {
                friendlyWarning = "Unable to compute percentages due to zero denominator.";
            }
            catch (Exception ex)
            {
                friendlyWarning = $"Analysis notice: {ex.Message}";
            }
            finally
            {
                if (assessments.Count == 0 && attendances.Count == 0 && friendlyWarning == null)
                {
                    friendlyWarning = "Awaiting initial marks and attendance records.";
                }
            }

            // Unit II: Polymorphic evaluation via BaseRule array
            BaseRule[] rules = new BaseRule[]
            {
                new MarksRule(marksThreshold),
                new AttendanceRule(attendanceThreshold)
            };

            var reasons = new List<string>();
            bool needsReview = false;
            foreach (BaseRule rule in rules)
            {
                RuleEvaluationResult eval = rule.Evaluate(metrics);
                if (eval.IsFlagged)
                {
                    needsReview = true;
                    reasons.Add(eval.Reason);
                }
            }

            // Compute subject-wise breakdown and focus subjects
            var subjectBreakdown = BuildSubjectBreakdown(assessments, attendances, marksThreshold);
            var focusSubjects = new List<SubjectPerformanceItem>();
            foreach (var subItem in subjectBreakdown)
            {
                if (subItem.NeedsFocus)
                {
                    focusSubjects.Add(subItem);
                }
            }

            var latestPlan = _context.RemedialPlans
                .Where(p => p.StudentId == studentId)
                .OrderBy(p => p.Id)
                .ToList()
                .LastOrDefault();

            return new StudentAnalysisResult
            {
                StudentId = student.Id,
                RollNo = student.RollNo,
                FullName = FormatDisplayName(student.FullName),
                ClassName = student.ClassName,
                Section = student.Section,
                MarksPercentage = metrics.MarksPercentage,
                AttendancePercentage = metrics.AttendancePercentage,
                MarksThreshold = marksThreshold,
                AttendanceThreshold = attendanceThreshold,
                NeedsReview = needsReview,
                Status = needsReview ? "Needs Teacher Review" : "Regular Monitoring",
                Reasons = reasons,
                SubjectBreakdown = subjectBreakdown,
                FocusSubjects = focusSubjects,
                LatestPlanStatus = latestPlan?.Status,
                LatestPlanNotes = latestPlan?.Notes,
                FriendlyWarning = friendlyWarning
            };
        }

        public List<StudentAnalysisResult> GetStudentsNeedingReview()
        {
            var ruleSetting = _context.RuleSettings.OrderBy(r => r.Id).FirstOrDefault();
            double marksThreshold = ruleSetting?.MarksThreshold ?? 40.0;
            double attendanceThreshold = ruleSetting?.AttendanceThreshold ?? 75.0;

            // Unit V: Execute SQL Server Stored Procedure via EF Core FromSqlInterpolated
            var spRows = _context.StudentPerformanceView
                .FromSqlInterpolated($"EXEC dbo.sp_GetStudentsNeedingReview @MarksThreshold={marksThreshold}, @AttendanceThreshold={attendanceThreshold}")
                .ToList();

            var results = new List<StudentAnalysisResult>();
            foreach (var row in spRows)
            {
                var detail = AnalyzeStudent(row.StudentId);
                if (detail != null)
                {
                    results.Add(detail);
                }
            }

            return results;
        }

        public List<StudentAnalysisResult> GetRankedStudents(string? classFilter = null)
        {
            var query = _context.Students.AsQueryable();
            if (!string.IsNullOrWhiteSpace(classFilter))
            {
                string cls = classFilter.Trim();
                query = query.Where(s => s.ClassName == cls);
            }

            var students = query.OrderBy(s => s.RollNo).ToList();
            int count = students.Count;
            if (count == 0)
            {
                return new List<StudentAnalysisResult>();
            }

            // Unit II Practical: Arrays and hand-written Bubble Sort
            var items = new StudentAnalysisResult[count];
            var scores = new double[count];

            for (int i = 0; i < count; i++)
            {
                var analysis = AnalyzeStudent(students[i].Id)!;
                items[i] = analysis;
                scores[i] = analysis.MarksPercentage;
            }

            // Bubble Sort descending by MarksPercentage
            for (int i = 0; i < count - 1; i++)
            {
                for (int j = 0; j < count - i - 1; j++)
                {
                    if (scores[j] < scores[j + 1])
                    {
                        double tempScore = scores[j];
                        scores[j] = scores[j + 1];
                        scores[j + 1] = tempScore;

                        StudentAnalysisResult tempItem = items[j];
                        items[j] = items[j + 1];
                        items[j + 1] = tempItem;
                    }
                }
            }

            var ranked = new List<StudentAnalysisResult>(count);
            for (int i = 0; i < count; i++)
            {
                ranked.Add(items[i]);
            }
            return ranked;
        }

        // Unit II: String methods (Trim, Split, ToUpper, Substring)
        private static string FormatDisplayName(string rawName)
        {
            if (string.IsNullOrWhiteSpace(rawName))
            {
                return string.Empty;
            }

            string[] parts = rawName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < parts.Length; i++)
            {
                string word = parts[i].ToLower();
                if (word.Length > 1)
                {
                    parts[i] = char.ToUpper(word[0]) + word.Substring(1);
                }
                else
                {
                    parts[i] = word.ToUpper();
                }
            }
            return string.Join(" ", parts);
        }

        private static List<SubjectPerformanceItem> BuildSubjectBreakdown(
            List<Assessment> assessments,
            List<Attendance> attendances,
            double marksThreshold)
        {
            var subjectMap = new Dictionary<int, Subject>();
            var obtainedMap = new Dictionary<int, double>();
            var maxMap = new Dictionary<int, double>();
            var presentMap = new Dictionary<int, int>();
            var totalAttMap = new Dictionary<int, int>();

            foreach (var a in assessments)
            {
                if (a.Subject == null) continue;
                subjectMap[a.SubjectId] = a.Subject;
                obtainedMap[a.SubjectId] = obtainedMap.GetValueOrDefault(a.SubjectId, 0) + a.MarksObtained;
                maxMap[a.SubjectId] = maxMap.GetValueOrDefault(a.SubjectId, 0) + a.MaxMarks;
            }

            foreach (var att in attendances)
            {
                if (att.Subject == null) continue;
                subjectMap[att.SubjectId] = att.Subject;
                totalAttMap[att.SubjectId] = totalAttMap.GetValueOrDefault(att.SubjectId, 0) + 1;
                if (att.IsPresent)
                {
                    presentMap[att.SubjectId] = presentMap.GetValueOrDefault(att.SubjectId, 0) + 1;
                }
            }

            var breakdown = new List<SubjectPerformanceItem>();
            foreach (var kvp in subjectMap)
            {
                int subId = kvp.Key;
                Subject sub = kvp.Value;

                double max = maxMap.GetValueOrDefault(subId, 0);
                double marksPct = max > 0 ? Math.Round(obtainedMap.GetValueOrDefault(subId, 0) * 100.0 / max, 1) : 0;

                int attTotal = totalAttMap.GetValueOrDefault(subId, 0);
                double attPct = attTotal > 0 ? Math.Round(presentMap.GetValueOrDefault(subId, 0) * 100.0 / attTotal, 1) : 0;

                bool needsFocus = max > 0 && marksPct < marksThreshold;

                breakdown.Add(new SubjectPerformanceItem
                {
                    SubjectId = subId,
                    SubjectCode = sub.Code,
                    SubjectName = sub.Name,
                    MarksPercentage = marksPct,
                    AttendancePercentage = attPct,
                    NeedsFocus = needsFocus
                });
            }

            return breakdown;
        }
    }
}
