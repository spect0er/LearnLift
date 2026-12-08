using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LearnLift.Data;
using LearnLift.Models;

namespace LearnLift.Controllers
{
    // Unit III & IV: Subjects CRUD restricted to Admin role
    [Authorize(Roles = "Admin")]
    public class SubjectsController : Controller
    {
        private readonly AppDbContext _context;

        public SubjectsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var subjects = _context.Subjects.OrderBy(s => s.Code).ToList();
            return View(subjects);
        }

        public IActionResult Create()
        {
            return View(new SubjectFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SubjectFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string normalizedCode = model.Code.Trim().ToUpper();
            var existing = _context.Subjects.FirstOrDefault(s => s.Code.ToUpper() == normalizedCode);
            if (existing != null)
            {
                ModelState.AddModelError("Code", "A subject with this code already exists.");
                return View(model);
            }

            var subject = new Subject
            {
                Code = normalizedCode,
                Name = model.Name.Trim(),
                Semester = model.Semester.Trim(),
                Description = model.Description?.Trim()
            };

            _context.Subjects.Add(subject);
            _context.SaveChanges();

            TempData["SuccessMessage"] = $"Subject {subject.Code} - {subject.Name} created.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var subject = _context.Subjects.FirstOrDefault(s => s.Id == id);
            if (subject == null)
            {
                TempData["ErrorMessage"] = "Subject not found.";
                return RedirectToAction(nameof(Index));
            }

            var model = new SubjectFormViewModel
            {
                Id = subject.Id,
                Code = subject.Code,
                Name = subject.Name,
                Semester = subject.Semester,
                Description = subject.Description
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, SubjectFormViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string normalizedCode = model.Code.Trim().ToUpper();
            var duplicate = _context.Subjects.FirstOrDefault(s => s.Code.ToUpper() == normalizedCode && s.Id != id);
            if (duplicate != null)
            {
                ModelState.AddModelError("Code", "Another subject already uses this code.");
                return View(model);
            }

            var subject = _context.Subjects.FirstOrDefault(s => s.Id == id);
            if (subject == null)
            {
                TempData["ErrorMessage"] = "Subject not found.";
                return RedirectToAction(nameof(Index));
            }

            subject.Code = normalizedCode;
            subject.Name = model.Name.Trim();
            subject.Semester = model.Semester.Trim();
            subject.Description = model.Description?.Trim();

            _context.SaveChanges();
            TempData["SuccessMessage"] = $"Subject {subject.Code} updated.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var subject = _context.Subjects.FirstOrDefault(s => s.Id == id);
            if (subject == null)
            {
                TempData["ErrorMessage"] = "Subject not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(subject);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var subject = _context.Subjects.FirstOrDefault(s => s.Id == id);
            if (subject == null)
            {
                TempData["ErrorMessage"] = "Subject not found.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                string label = $"{subject.Code} - {subject.Name}";
                _context.Subjects.Remove(subject);
                _context.SaveChanges();
                TempData["SuccessMessage"] = $"Subject {label} removed.";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Cannot delete this subject because remedial plans reference it.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
