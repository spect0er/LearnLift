using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LearnLift.Data;
using LearnLift.Models;

namespace LearnLift.Controllers
{
    // Unit III & IV: Student CRUD Controller with QueryString Search, Filter, Pagination, and Validation
    [Authorize]
    public class StudentsController : Controller
    {
        private readonly AppDbContext _context;
        private const int PageSize = 10;

        public StudentsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Students?search=...&classFilter=...&page=1
        public IActionResult Index(string? search, string? classFilter, int page = 1)
        {
            var query = _context.Students.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                string term = search.Trim().ToLower();
                query = query.Where(s => s.FullName.ToLower().Contains(term) || s.RollNo.ToLower().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(classFilter))
            {
                string cls = classFilter.Trim();
                query = query.Where(s => s.ClassName == cls);
            }

            var orderedStudents = query.OrderBy(s => s.RollNo).ToList();

            // Unit II: Hand-written pagination using loops and integer math
            int totalCount = orderedStudents.Count;
            int totalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
            if (totalPages < 1) totalPages = 1;
            if (page < 1) page = 1;
            if (page > totalPages) page = totalPages;

            int startIndex = (page - 1) * PageSize;
            var pagedStudents = new List<Student>();
            for (int i = startIndex; i < startIndex + PageSize && i < totalCount; i++)
            {
                pagedStudents.Add(orderedStudents[i]);
            }

            // Collect unique class names with a simple loop
            var allClasses = new List<string>();
            var rawClasses = _context.Students.Select(s => s.ClassName).OrderBy(c => c).ToList();
            foreach (string cls in rawClasses)
            {
                if (!allClasses.Contains(cls))
                {
                    allClasses.Add(cls);
                }
            }

            var model = new StudentListViewModel
            {
                Students = pagedStudents,
                AvailableClasses = allClasses,
                Search = search,
                ClassFilter = classFilter,
                Pagination = new PaginationViewModel
                {
                    CurrentPage = page,
                    TotalPages = totalPages,
                    ControllerName = "Students",
                    ActionName = "Index",
                    Search = search,
                    ClassFilter = classFilter
                }
            };

            return View(model);
        }

        // GET: /Students/Details/5
        public IActionResult Details(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                TempData["ErrorMessage"] = "Student record was not found.";
                return RedirectToAction(nameof(Index));
            }

            var assessments = _context.Assessments
                .Include(a => a.Subject)
                .Where(a => a.StudentId == id)
                .OrderBy(a => a.AssessmentDate)
                .ToList();

            var attendances = _context.Attendances
                .Include(a => a.Subject)
                .Where(a => a.StudentId == id)
                .OrderBy(a => a.Date)
                .ToList();

            var plans = _context.RemedialPlans
                .Include(p => p.Subject)
                .Where(p => p.StudentId == id)
                .OrderBy(p => p.StartDate)
                .ToList();

            // Unit V: Call Stored Procedure sp_GetStudentProgress for chart data
            var progressRows = _context.StudentProgressRows
                .FromSqlInterpolated($"EXEC dbo.sp_GetStudentProgress @StudentId={id}")
                .ToList();

            double totalObtained = 0;
            double totalMax = 0;
            foreach (var item in assessments)
            {
                totalObtained += item.MarksObtained;
                totalMax += item.MaxMarks;
            }
            double avgMarksPct = totalMax > 0 ? Math.Round(totalObtained * 100.0 / totalMax, 1) : 0.0;

            int presentCount = 0;
            foreach (var att in attendances)
            {
                if (att.IsPresent) presentCount++;
            }
            double attendancePct = attendances.Count > 0 ? Math.Round(presentCount * 100.0 / attendances.Count, 1) : 0.0;

            var rule = _context.RuleSettings.OrderBy(r => r.Id).FirstOrDefault();
            double marksThreshold = rule?.MarksThreshold ?? 40.0;
            double attendanceThreshold = rule?.AttendanceThreshold ?? 75.0;

            string statusLabel = "Regular Monitoring";
            if ((assessments.Count > 0 && avgMarksPct < marksThreshold) ||
                (attendances.Count > 0 && attendancePct < attendanceThreshold))
            {
                statusLabel = "Needs Teacher Review";
            }

            ViewBag.Assessments = assessments;
            ViewBag.Attendances = attendances;
            ViewBag.RemedialPlans = plans;
            ViewBag.AverageMarks = avgMarksPct;
            ViewBag.AttendancePercentage = attendancePct;
            ViewBag.StatusLabel = statusLabel;
            ViewBag.ProgressRows = progressRows;

            // Find earliest active remedial plan start date for before/after chart marker
            DateTime? planStartDate = null;
            foreach (var p in plans)
            {
                if (p.Status != "Dismissed")
                {
                    planStartDate = p.StartDate;
                    break;
                }
            }
            ViewBag.PlanStartDate = planStartDate?.ToString("yyyy-MM-dd");

            return View(student);
        }

        // GET: /Students/Create
        public IActionResult Create()
        {
            return View(new StudentFormViewModel());
        }

        // POST: /Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(StudentFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string normalizedRoll = model.RollNo.Trim().ToUpper();
            var existing = _context.Students.FirstOrDefault(s => s.RollNo.ToUpper() == normalizedRoll);
            if (existing != null)
            {
                ModelState.AddModelError("RollNo", "A student with this Roll Number already exists.");
                return View(model);
            }

            var student = new Student
            {
                RollNo = model.RollNo.Trim().ToUpper(),
                FullName = model.FullName.Trim(),
                ClassName = model.ClassName.Trim(),
                Section = model.Section.Trim().ToUpper(),
                Email = model.Email.Trim(),
                GuardianContact = model.GuardianContact.Trim(),
                CreatedOn = DateTime.UtcNow
            };

            _context.Students.Add(student);
            _context.SaveChanges();

            TempData["SuccessMessage"] = $"Student {student.FullName} ({student.RollNo}) added successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Students/Edit/5
        public IActionResult Edit(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                TempData["ErrorMessage"] = "Student record was not found.";
                return RedirectToAction(nameof(Index));
            }

            var model = new StudentFormViewModel
            {
                Id = student.Id,
                RollNo = student.RollNo,
                FullName = student.FullName,
                ClassName = student.ClassName,
                Section = student.Section,
                Email = student.Email,
                GuardianContact = student.GuardianContact
            };

            return View(model);
        }

        // POST: /Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, StudentFormViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string normalizedRoll = model.RollNo.Trim().ToUpper();
            var duplicate = _context.Students.FirstOrDefault(s => s.RollNo.ToUpper() == normalizedRoll && s.Id != id);
            if (duplicate != null)
            {
                ModelState.AddModelError("RollNo", "Another student already uses this Roll Number.");
                return View(model);
            }

            var student = _context.Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                TempData["ErrorMessage"] = "Student record was not found.";
                return RedirectToAction(nameof(Index));
            }

            student.RollNo = model.RollNo.Trim().ToUpper();
            student.FullName = model.FullName.Trim();
            student.ClassName = model.ClassName.Trim();
            student.Section = model.Section.Trim().ToUpper();
            student.Email = model.Email.Trim();
            student.GuardianContact = model.GuardianContact.Trim();

            _context.SaveChanges();

            TempData["SuccessMessage"] = $"Student {student.FullName} updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Students/Delete/5
        public IActionResult Delete(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                TempData["ErrorMessage"] = "Student record was not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(student);
        }

        // POST: /Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                TempData["ErrorMessage"] = "Student record was not found.";
                return RedirectToAction(nameof(Index));
            }

            string name = student.FullName;
            _context.Students.Remove(student);
            _context.SaveChanges();

            TempData["SuccessMessage"] = $"Student {name} removed.";
            return RedirectToAction(nameof(Index));
        }
    }
}
