using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LearnLift.Data;
using LearnLift.Models;

namespace LearnLift.Controllers
{
    // Unit III & IV: Remedial Plans CRUD & Progress Status Controller
    [Authorize]
    public class PlansController : Controller
    {
        private readonly AppDbContext _context;

        public PlansController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? statusFilter)
        {
            var query = _context.RemedialPlans
                .Include(p => p.Student)
                .Include(p => p.Subject)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(statusFilter))
            {
                string st = statusFilter.Trim();
                query = query.Where(p => p.Status == st);
            }

            var plans = query.OrderBy(p => p.StartDate).ToList();
            plans.Reverse(); // newest first

            ViewBag.StatusFilter = statusFilter;
            return View(plans);
        }

        public IActionResult Create(int? studentId)
        {
            var model = new RemedialPlanFormViewModel
            {
                StudentId = studentId ?? 0,
                StartDate = DateTime.Today,
                Status = "Planned",
                SelectedActivities = new List<string> { "Revision Notes" }
            };

            PopulateLists(model.StudentId, model.SubjectId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(RemedialPlanFormViewModel model)
        {
            if (model.SelectedActivities == null || model.SelectedActivities.Count == 0)
            {
                ModelState.AddModelError("", "Please select at least one remedial activity.");
            }

            if (!ModelState.IsValid)
            {
                PopulateLists(model.StudentId, model.SubjectId);
                return View(model);
            }

            string teacherName = HttpContext.Session.GetString("DisplayName") ?? User.Identity?.Name ?? "Teacher";

            var plan = new RemedialPlan
            {
                StudentId = model.StudentId,
                SubjectId = model.SubjectId,
                RecommendedActivities = string.Join(", ", model.SelectedActivities!),
                Notes = model.Notes?.Trim(),
                StartDate = model.StartDate,
                Status = model.Status,
                CreatedBy = teacherName,
                CreatedOn = DateTime.UtcNow
            };

            _context.RemedialPlans.Add(plan);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Remedial plan created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var plan = _context.RemedialPlans
                .Include(p => p.Student)
                .Include(p => p.Subject)
                .FirstOrDefault(p => p.Id == id);

            if (plan == null)
            {
                TempData["ErrorMessage"] = "Remedial plan not found.";
                return RedirectToAction(nameof(Index));
            }

            var selected = new List<string>();
            if (!string.IsNullOrWhiteSpace(plan.RecommendedActivities))
            {
                string[] parts = plan.RecommendedActivities.Split(',', StringSplitOptions.RemoveEmptyEntries);
                foreach (string part in parts)
                {
                    selected.Add(part.Trim());
                }
            }

            var model = new RemedialPlanFormViewModel
            {
                Id = plan.Id,
                StudentId = plan.StudentId,
                SubjectId = plan.SubjectId ?? 0,
                SelectedActivities = selected,
                Notes = plan.Notes,
                StartDate = plan.StartDate,
                Status = plan.Status
            };

            PopulateLists(model.StudentId, model.SubjectId);
            ViewBag.StudentName = plan.Student?.FullName ?? "Student";
            ViewBag.MatchingResources = plan.SubjectId.HasValue
                ? _context.LearningResources.Where(r => r.SubjectId == plan.SubjectId.Value).OrderBy(r => r.Title).ToList()
                : new List<LearningResource>();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, RemedialPlanFormViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (model.SelectedActivities == null || model.SelectedActivities.Count == 0)
            {
                ModelState.AddModelError("", "Please select at least one remedial activity.");
            }

            if (!ModelState.IsValid)
            {
                PopulateLists(model.StudentId, model.SubjectId);
                return View(model);
            }

            var plan = _context.RemedialPlans.FirstOrDefault(p => p.Id == id);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Remedial plan not found.";
                return RedirectToAction(nameof(Index));
            }

            plan.SubjectId = model.SubjectId > 0 ? model.SubjectId : null;
            plan.RecommendedActivities = string.Join(", ", model.SelectedActivities!);
            plan.Notes = model.Notes?.Trim();
            plan.StartDate = model.StartDate;
            plan.Status = model.Status;

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Remedial plan updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var plan = _context.RemedialPlans.FirstOrDefault(p => p.Id == id);
            if (plan != null)
            {
                _context.RemedialPlans.Remove(plan);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Remedial plan deleted.";
            }
            return RedirectToAction(nameof(Index));
        }

        private void PopulateLists(int studentId, int subjectId)
        {
            ViewBag.Students = new SelectList(_context.Students.OrderBy(s => s.RollNo).ToList(), "Id", "FullName", studentId);
            ViewBag.Subjects = new SelectList(_context.Subjects.OrderBy(s => s.Name).ToList(), "Id", "Name", subjectId);
            ViewBag.AllActivities = new[] { "Revision Notes", "Practice Questions", "Extra Teaching Session" };
        }
    }
}
