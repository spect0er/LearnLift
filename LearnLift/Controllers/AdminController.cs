using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LearnLift.Data;
using LearnLift.Models;

namespace LearnLift.Controllers
{
    public class CreateUserViewModel
    {
        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Display Name")]
        public string DisplayName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(120)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "Teacher";
    }

    // Unit IV: Admin-only configuration for Rule Thresholds and User Management
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult RuleSettings()
        {
            var setting = _context.RuleSettings.OrderBy(r => r.Id).FirstOrDefault() ?? new RuleSetting();
            return View(setting);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RuleSettings(RuleSetting model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existing = _context.RuleSettings.OrderBy(r => r.Id).FirstOrDefault();
            string adminName = HttpContext.Session.GetString("DisplayName") ?? User.Identity?.Name ?? "Admin";

            if (existing == null)
            {
                model.UpdatedBy = adminName;
                model.UpdatedOn = DateTime.UtcNow;
                _context.RuleSettings.Add(model);
            }
            else
            {
                existing.MarksThreshold = model.MarksThreshold;
                existing.AttendanceThreshold = model.AttendanceThreshold;
                existing.UpdatedBy = adminName;
                existing.UpdatedOn = DateTime.UtcNow;
            }

            _context.SaveChanges();
            TempData["SuccessMessage"] = $"Rule thresholds updated (Marks: {model.MarksThreshold}%, Attendance: {model.AttendanceThreshold}%).";
            return RedirectToAction(nameof(RuleSettings));
        }

        public IActionResult Users()
        {
            var users = _context.AppUsers.OrderBy(u => u.Username).ToList();
            return View(users);
        }

        public IActionResult CreateUser()
        {
            return View(new CreateUserViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateUser(CreateUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string normalized = model.Username.Trim().ToLowerInvariant();
            var exists = _context.AppUsers.FirstOrDefault(u => u.Username.ToLower() == normalized);
            if (exists != null)
            {
                ModelState.AddModelError("Username", "Username is already taken.");
                return View(model);
            }

            var user = new AppUser
            {
                Username = normalized,
                DisplayName = model.DisplayName.Trim(),
                Email = model.Email.Trim(),
                PasswordHash = PasswordHasher.HashPassword(model.Password),
                Role = model.Role == "Admin" ? "Admin" : "Teacher",
                IsActive = true,
                CreatedOn = DateTime.UtcNow
            };

            _context.AppUsers.Add(user);
            _context.SaveChanges();

            TempData["SuccessMessage"] = $"User {user.Username} ({user.Role}) created.";
            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleUserStatus(int id)
        {
            var user = _context.AppUsers.FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction(nameof(Users));
            }

            if (string.Equals(user.Username, User.Identity?.Name, StringComparison.OrdinalIgnoreCase))
            {
                TempData["ErrorMessage"] = "You cannot deactivate your own active account.";
                return RedirectToAction(nameof(Users));
            }

            user.IsActive = !user.IsActive;
            _context.SaveChanges();
            TempData["SuccessMessage"] = $"Account {user.Username} is now {(user.IsActive ? "Active" : "Disabled")}.";
            return RedirectToAction(nameof(Users));
        }
    }
}
