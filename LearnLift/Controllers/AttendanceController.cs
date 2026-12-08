using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LearnLift.Data;
using LearnLift.Models;

namespace LearnLift.Controllers
{
    // Unit III & IV: Attendance Controller (per student, per subject, per date)
    [Authorize]
    public class AttendanceController : Controller
    {
        private readonly AppDbContext _context;

        public AttendanceController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(int? studentId, int? subjectId, string? classFilter)
        {
            var query = _context.Attendances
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

            var allMatching = query.OrderBy(a => a.Date).ToList();

            // Compute attendance percentage per student using simple loops/dictionaries
            var studentTotals = new Dictionary<int, int>();
            var studentPresent = new Dictionary<int, int>();
            var studentInfo = new Dictionary<int, Student>();

            var subjectTotals = new Dictionary<int, int>();
            var subjectPresent = new Dictionary<int, int>();
            var subjectInfo = new Dictionary<int, Subject>();

            foreach (var rec in allMatching)
            {
                if (rec.Student != null)
                {
                    studentInfo[rec.StudentId] = rec.Student;
                    if (!studentTotals.ContainsKey(rec.StudentId))
                    {
                        studentTotals[rec.StudentId] = 0;
                        studentPresent[rec.StudentId] = 0;
                    }
                    studentTotals[rec.StudentId]++;
                    if (rec.IsPresent) studentPresent[rec.StudentId]++;
                }

                if (rec.Subject != null)
                {
                    subjectInfo[rec.SubjectId] = rec.Subject;
                    if (!subjectTotals.ContainsKey(rec.SubjectId))
                    {
                        subjectTotals[rec.SubjectId] = 0;
                        subjectPresent[rec.SubjectId] = 0;
                    }
                    subjectTotals[rec.SubjectId]++;
                    if (rec.IsPresent) subjectPresent[rec.SubjectId]++;
                }
            }

            var studentSummaries = new List<AttendanceSummaryRow>();
            foreach (var kvp in studentInfo)
            {
                int total = studentTotals[kvp.Key];
                int present = studentPresent[kvp.Key];
                double pct = total > 0 ? Math.Round(present * 100.0 / total, 1) : 0.0;
                studentSummaries.Add(new AttendanceSummaryRow
                {
                    Label = $"{kvp.Value.RollNo} - {kvp.Value.FullName}",
                    SubLabel = kvp.Value.ClassName,
                    TotalSessions = total,
                    PresentSessions = present,
                    Percentage = pct
                });
            }

            var subjectSummaries = new List<AttendanceSummaryRow>();
            foreach (var kvp in subjectInfo)
            {
                int total = subjectTotals[kvp.Key];
                int present = subjectPresent[kvp.Key];
                double pct = total > 0 ? Math.Round(present * 100.0 / total, 1) : 0.0;
                subjectSummaries.Add(new AttendanceSummaryRow
                {
                    Label = $"{kvp.Value.Code} - {kvp.Value.Name}",
                    SubLabel = kvp.Value.Semester,
                    TotalSessions = total,
                    PresentSessions = present,
                    Percentage = pct
                });
            }

            // Show most recent 100 detail rows for fast rendering
            var recentRecords = new List<Attendance>();
            for (int i = allMatching.Count - 1; i >= 0 && recentRecords.Count < 100; i--)
            {
                recentRecords.Add(allMatching[i]);
            }

            ViewBag.Students = new SelectList(_context.Students.OrderBy(s => s.RollNo).ToList(), "Id", "FullName", studentId);
            ViewBag.Subjects = new SelectList(_context.Subjects.OrderBy(s => s.Name).ToList(), "Id", "Name", subjectId);
            ViewBag.Classes = new SelectList(GetClassList(), classFilter);

            var model = new AttendanceIndexViewModel
            {
                Records = recentRecords,
                StudentSummaries = studentSummaries,
                SubjectSummaries = subjectSummaries,
                SelectedStudentId = studentId,
                SelectedSubjectId = subjectId,
                ClassFilter = classFilter
            };

            return View(model);
        }

        // GET: /Attendance/Mark?className=...
        public IActionResult Mark(string? className)
        {
            var classes = GetClassList();
            string selectedClass = !string.IsNullOrWhiteSpace(className)
                ? className.Trim()
                : (classes.Count > 0 ? classes[0] : string.Empty);

            var students = _context.Students
                .Where(s => s.ClassName == selectedClass)
                .OrderBy(s => s.RollNo)
                .ToList();

            var model = new AttendanceMarkViewModel
            {
                ClassName = selectedClass,
                Date = DateTime.Today
            };

            foreach (var s in students)
            {
                model.Rows.Add(new AttendanceMarkRowViewModel
                {
                    StudentId = s.Id,
                    RollNo = s.RollNo,
                    FullName = s.FullName,
                    IsPresent = true
                });
            }

            ViewBag.Classes = new SelectList(classes, selectedClass);
            ViewBag.Subjects = new SelectList(_context.Subjects.OrderBy(s => s.Name).ToList(), "Id", "Name");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Mark(AttendanceMarkViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Classes = new SelectList(GetClassList(), model.ClassName);
                ViewBag.Subjects = new SelectList(_context.Subjects.OrderBy(s => s.Name).ToList(), "Id", "Name", model.SubjectId);
                return View(model);
            }

            int savedCount = 0;
            foreach (var row in model.Rows)
            {
                var existing = _context.Attendances.FirstOrDefault(a =>
                    a.StudentId == row.StudentId &&
                    a.SubjectId == model.SubjectId &&
                    a.Date.Date == model.Date.Date);

                if (existing != null)
                {
                    existing.IsPresent = row.IsPresent;
                }
                else
                {
                    _context.Attendances.Add(new Attendance
                    {
                        StudentId = row.StudentId,
                        SubjectId = model.SubjectId,
                        Date = model.Date.Date,
                        IsPresent = row.IsPresent
                    });
                }
                savedCount++;
            }

            _context.SaveChanges();
            TempData["SuccessMessage"] = $"Recorded attendance for {savedCount} student(s) on {model.Date:dd MMM yyyy}.";
            return RedirectToAction(nameof(Index), new { subjectId = model.SubjectId, classFilter = model.ClassName });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var record = _context.Attendances.FirstOrDefault(a => a.Id == id);
            if (record != null)
            {
                _context.Attendances.Remove(record);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Attendance record deleted.";
            }
            return RedirectToAction(nameof(Index));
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
