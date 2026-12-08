using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LearnLift.Data;
using LearnLift.Models;

namespace LearnLift.Controllers
{
    // Unit III & IV: Assessments & Bulk Marks Entry Controller
    [Authorize]
    public class AssessmentsController : Controller
    {
        private readonly AppDbContext _context;

        public AssessmentsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(int? studentId, int? subjectId, string? classFilter)
        {
            var query = _context.Assessments
                .Include(a => a.Student)
                .Include(a => a.Subject)
                .AsQueryable();

            if (studentId.HasValue)
            {
                query = query.Where(a => a.StudentId == studentId.Value);
            }

            if (subjectId.HasValue)
            {
                query = query.Where(a => a.SubjectId == subjectId.Value);
            }

            if (!string.IsNullOrWhiteSpace(classFilter))
            {
                string cls = classFilter.Trim();
                query = query.Where(a => a.Student != null && a.Student.ClassName == cls);
            }

            var list = query
                .OrderBy(a => a.Student != null ? a.Student.RollNo : "")
                .ToList();

            PopulateFilterLists(studentId, subjectId, classFilter);
            return View(list);
        }

        public IActionResult Create(int? studentId)
        {
            var model = new AssessmentFormViewModel
            {
                StudentId = studentId ?? 0,
                AssessmentDate = DateTime.Today,
                MaxMarks = 100
            };
            PopulateDropdowns(model.StudentId, model.SubjectId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AssessmentFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                PopulateDropdowns(model.StudentId, model.SubjectId);
                return View(model);
            }

            var assessment = new Assessment
            {
                StudentId = model.StudentId,
                SubjectId = model.SubjectId,
                AssessmentType = model.AssessmentType,
                MarksObtained = model.MarksObtained,
                MaxMarks = model.MaxMarks,
                AssessmentDate = model.AssessmentDate,
                Remarks = model.Remarks?.Trim()
            };

            _context.Assessments.Add(assessment);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Assessment marks saved successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Assessments/BulkEntry?className=...
        public IActionResult BulkEntry(string? className)
        {
            var classes = GetClassList();
            string selectedClass = !string.IsNullOrWhiteSpace(className)
                ? className.Trim()
                : (classes.Count > 0 ? classes[0] : string.Empty);

            var studentsInClass = _context.Students
                .Where(s => s.ClassName == selectedClass)
                .OrderBy(s => s.RollNo)
                .ToList();

            var model = new BulkAssessmentEntryViewModel
            {
                ClassName = selectedClass,
                AssessmentDate = DateTime.Today,
                MaxMarks = 50,
                AssessmentType = "Quiz"
            };

            foreach (var student in studentsInClass)
            {
                model.Rows.Add(new BulkAssessmentRowViewModel
                {
                    StudentId = student.Id,
                    RollNo = student.RollNo,
                    FullName = student.FullName
                });
            }

            ViewBag.Classes = new SelectList(classes, selectedClass);
            ViewBag.Subjects = new SelectList(_context.Subjects.OrderBy(s => s.Name).ToList(), "Id", "Name");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BulkEntry(BulkAssessmentEntryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Classes = new SelectList(GetClassList(), model.ClassName);
                ViewBag.Subjects = new SelectList(_context.Subjects.OrderBy(s => s.Name).ToList(), "Id", "Name", model.SubjectId);
                return View(model);
            }

            bool hasRowErrors = false;
            int savedCount = 0;

            for (int i = 0; i < model.Rows.Count; i++)
            {
                var row = model.Rows[i];
                if (!row.MarksObtained.HasValue)
                {
                    continue;
                }

                if (row.MarksObtained.Value < 0 || row.MarksObtained.Value > model.MaxMarks)
                {
                    ModelState.AddModelError($"Rows[{i}].MarksObtained", $"Marks for {row.RollNo} must be between 0 and {model.MaxMarks}.");
                    hasRowErrors = true;
                }
            }

            if (hasRowErrors)
            {
                ViewBag.Classes = new SelectList(GetClassList(), model.ClassName);
                ViewBag.Subjects = new SelectList(_context.Subjects.OrderBy(s => s.Name).ToList(), "Id", "Name", model.SubjectId);
                return View(model);
            }

            foreach (var row in model.Rows)
            {
                if (!row.MarksObtained.HasValue)
                {
                    continue;
                }

                _context.Assessments.Add(new Assessment
                {
                    StudentId = row.StudentId,
                    SubjectId = model.SubjectId,
                    AssessmentType = model.AssessmentType,
                    MarksObtained = row.MarksObtained.Value,
                    MaxMarks = model.MaxMarks,
                    AssessmentDate = model.AssessmentDate,
                    Remarks = row.Remarks?.Trim()
                });
                savedCount++;
            }

            if (savedCount == 0)
            {
                TempData["ErrorMessage"] = "No marks were entered. Please enter marks for at least one student.";
                ViewBag.Classes = new SelectList(GetClassList(), model.ClassName);
                ViewBag.Subjects = new SelectList(_context.Subjects.OrderBy(s => s.Name).ToList(), "Id", "Name", model.SubjectId);
                return View(model);
            }

            _context.SaveChanges();
            TempData["SuccessMessage"] = $"Saved {savedCount} assessment record(s) for {model.ClassName}.";
            return RedirectToAction(nameof(Index), new { subjectId = model.SubjectId, classFilter = model.ClassName });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var assessment = _context.Assessments.FirstOrDefault(a => a.Id == id);
            if (assessment != null)
            {
                _context.Assessments.Remove(assessment);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Assessment record removed.";
            }
            return RedirectToAction(nameof(Index));
        }

        private void PopulateDropdowns(int selectedStudentId, int selectedSubjectId)
        {
            var students = _context.Students.OrderBy(s => s.RollNo).ToList();
            var studentItems = new List<SelectListItem>();
            foreach (var s in students)
            {
                studentItems.Add(new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = $"{s.RollNo} - {s.FullName} ({s.ClassName})",
                    Selected = s.Id == selectedStudentId
                });
            }

            ViewBag.Students = studentItems;
            ViewBag.Subjects = new SelectList(_context.Subjects.OrderBy(s => s.Name).ToList(), "Id", "Name", selectedSubjectId);
        }

        private void PopulateFilterLists(int? studentId, int? subjectId, string? classFilter)
        {
            ViewBag.Students = new SelectList(_context.Students.OrderBy(s => s.RollNo).ToList(), "Id", "FullName", studentId);
            ViewBag.Subjects = new SelectList(_context.Subjects.OrderBy(s => s.Name).ToList(), "Id", "Name", subjectId);
            ViewBag.Classes = new SelectList(GetClassList(), classFilter);
            ViewBag.SelectedClass = classFilter;
        }

        private List<string> GetClassList()
        {
            var list = new List<string>();
            var classes = _context.Students.Select(s => s.ClassName).OrderBy(c => c).ToList();
            foreach (string cls in classes)
            {
                if (!list.Contains(cls))
                {
                    list.Add(cls);
                }
            }
            return list;
        }
    }
}
