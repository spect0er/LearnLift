using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LearnLift.Data;
using LearnLift.Models;

namespace LearnLift.Controllers
{
    // Unit III & IV: Learning Resources CRUD restricted to Admin role
    [Authorize(Roles = "Admin")]
    public class ResourcesController : Controller
    {
        private readonly AppDbContext _context;

        public ResourcesController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(int? subjectId)
        {
            var query = _context.LearningResources
                .Include(r => r.Subject)
                .AsQueryable();

            if (subjectId.HasValue)
            {
                query = query.Where(r => r.SubjectId == subjectId.Value);
            }

            ViewBag.Subjects = new SelectList(_context.Subjects.OrderBy(s => s.Name).ToList(), "Id", "Name", subjectId);
            var list = query.OrderBy(r => r.Title).ToList();
            return View(list);
        }

        public IActionResult Create()
        {
            ViewBag.Subjects = new SelectList(_context.Subjects.OrderBy(s => s.Name).ToList(), "Id", "Name");
            return View(new LearningResource());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(LearningResource model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Subjects = new SelectList(_context.Subjects.OrderBy(s => s.Name).ToList(), "Id", "Name", model.SubjectId);
                return View(model);
            }

            model.CreatedOn = DateTime.UtcNow;
            _context.LearningResources.Add(model);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Learning resource added.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var resource = _context.LearningResources.FirstOrDefault(r => r.Id == id);
            if (resource == null)
            {
                TempData["ErrorMessage"] = "Resource not found.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Subjects = new SelectList(_context.Subjects.OrderBy(s => s.Name).ToList(), "Id", "Name", resource.SubjectId);
            return View(resource);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, LearningResource model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Subjects = new SelectList(_context.Subjects.OrderBy(s => s.Name).ToList(), "Id", "Name", model.SubjectId);
                return View(model);
            }

            var existing = _context.LearningResources.FirstOrDefault(r => r.Id == id);
            if (existing == null)
            {
                TempData["ErrorMessage"] = "Resource not found.";
                return RedirectToAction(nameof(Index));
            }

            existing.Title = model.Title.Trim();
            existing.SubjectId = model.SubjectId;
            existing.ResourceType = model.ResourceType;
            existing.ContentOrUrl = model.ContentOrUrl.Trim();
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Learning resource updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var resource = _context.LearningResources.FirstOrDefault(r => r.Id == id);
            if (resource != null)
            {
                _context.LearningResources.Remove(resource);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Learning resource removed.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
