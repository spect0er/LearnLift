using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LearnLift.Data;
using LearnLift.Models;
using LearnLift.Services;

namespace LearnLift.Controllers
{
    // Unit III & IV: Controller using DI-injected IPerformanceAnalyzer and IPlanRecommender
    [Authorize]
    public class AnalysisController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IPerformanceAnalyzer _analyzer;
        private readonly IPlanRecommender _recommender;

        public AnalysisController(
            AppDbContext context,
            IPerformanceAnalyzer analyzer,
            IPlanRecommender recommender)
        {
            _context = context;
            _analyzer = analyzer;
            _recommender = recommender;
        }

        // GET: /Analysis/NeedsReview
        public IActionResult NeedsReview()
        {
            var rule = _context.RuleSettings.OrderBy(r => r.Id).FirstOrDefault();
            ViewBag.MarksThreshold = rule?.MarksThreshold ?? 40.0;
            ViewBag.AttendanceThreshold = rule?.AttendanceThreshold ?? 75.0;

            var flagged = _analyzer.GetStudentsNeedingReview();
            return View(flagged);
        }

        // GET: /Analysis/RankedList?classFilter=...
        public IActionResult RankedList(string? classFilter)
        {
            var classes = new List<string>();
            foreach (string cls in _context.Students.Select(s => s.ClassName).OrderBy(c => c).ToList())
            {
                if (!classes.Contains(cls)) classes.Add(cls);
            }

            ViewBag.Classes = new SelectList(classes, classFilter);
            ViewBag.SelectedClass = classFilter;

            var ranked = _analyzer.GetRankedStudents(classFilter);
            return View(ranked);
        }

        // GET: /Analysis/ReviewStudent/5?subjectId=...
        public IActionResult ReviewStudent(int id, int? subjectId)
        {
            var analysis = _analyzer.AnalyzeStudent(id);
            if (analysis == null)
            {
                TempData["ErrorMessage"] = "Student not found.";
                return RedirectToAction(nameof(NeedsReview));
            }

            var subjects = _context.Subjects.OrderBy(s => s.Name).ToList();
            int? chosenSubjectId = subjectId;
            if (!chosenSubjectId.HasValue && analysis.FocusSubjects.Count > 0)
            {
                chosenSubjectId = analysis.FocusSubjects[0].SubjectId;
            }
            else if (!chosenSubjectId.HasValue && subjects.Count > 0)
            {
                chosenSubjectId = subjects[0].Id;
            }

            var suggestedActivities = _recommender.SuggestActivities(
                analysis.MarksPercentage,
                analysis.AttendancePercentage,
                analysis.MarksThreshold,
                analysis.AttendanceThreshold);

            var resources = new List<LearningResource>();
            if (chosenSubjectId.HasValue)
            {
                resources = _context.LearningResources
                    .Include(r => r.Subject)
                    .Where(r => r.SubjectId == chosenSubjectId.Value)
                    .OrderBy(r => r.Title)
                    .ToList();
            }

            ViewBag.Subjects = new SelectList(subjects, "Id", "Name", chosenSubjectId);
            ViewBag.AllActivities = new[] { "Revision Notes", "Practice Questions", "Extra Teaching Session" };

            var model = new ReviewStudentViewModel
            {
                Analysis = analysis,
                StudentId = id,
                SelectedSubjectId = chosenSubjectId,
                SelectedActivities = suggestedActivities,
                StartDate = DateTime.Today,
                Status = "Planned",
                MatchingResources = resources
            };

            return View(model);
        }

        // POST: /Analysis/AcceptFlag
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AcceptFlag(ReviewStudentViewModel model)
        {
            if (model.SelectedActivities == null || model.SelectedActivities.Count == 0)
            {
                TempData["ErrorMessage"] = "Please select at least one remedial activity.";
                return RedirectToAction(nameof(ReviewStudent), new { id = model.StudentId, subjectId = model.SelectedSubjectId });
            }

            string teacherName = HttpContext.Session.GetString("DisplayName") ?? User.Identity?.Name ?? "Teacher";
            string activitiesText = string.Join(", ", model.SelectedActivities);

            var plan = new RemedialPlan
            {
                StudentId = model.StudentId,
                SubjectId = model.SelectedSubjectId,
                RecommendedActivities = activitiesText,
                Notes = model.Notes?.Trim(),
                StartDate = model.StartDate,
                Status = model.Status,
                CreatedBy = teacherName,
                CreatedOn = DateTime.UtcNow
            };

            _context.RemedialPlans.Add(plan);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Remedial learning plan created successfully.";
            return RedirectToAction("Index", "Plans");
        }

        // POST: /Analysis/DismissFlag
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DismissFlag(int studentId, string? dismissalNote)
        {
            if (string.IsNullOrWhiteSpace(dismissalNote))
            {
                TempData["ErrorMessage"] = "Please provide a short note explaining why this suggestion is dismissed.";
                return RedirectToAction(nameof(ReviewStudent), new { id = studentId });
            }

            string teacherName = HttpContext.Session.GetString("DisplayName") ?? User.Identity?.Name ?? "Teacher";

            var dismissalRecord = new RemedialPlan
            {
                StudentId = studentId,
                SubjectId = null,
                RecommendedActivities = "Suggestion Reviewed & Dismissed",
                Notes = dismissalNote.Trim(),
                StartDate = DateTime.Today,
                Status = "Dismissed",
                CreatedBy = teacherName,
                CreatedOn = DateTime.UtcNow
            };

            _context.RemedialPlans.Add(dismissalRecord);
            _context.SaveChanges();

            TempData["InfoMessage"] = "Review suggestion dismissed with your note.";
            return RedirectToAction(nameof(NeedsReview));
        }
    }
}
