using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LearnLift.Data;
using LearnLift.Models;

namespace LearnLift.Controllers
{
    // Unit III & V: Dashboard Controller reading SQL Server Views via EF Core FromSqlRaw
    [Authorize]
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Unit V: Query SQL Server Views vw_StudentPerformance and vw_SubjectAverage
            var studentRows = _context.StudentPerformanceView
                .FromSqlRaw("SELECT * FROM dbo.vw_StudentPerformance")
                .ToList();

            var subjectRows = _context.SubjectAverageView
                .FromSqlRaw("SELECT * FROM dbo.vw_SubjectAverage")
                .OrderBy(s => s.SubjectCode)
                .ToList();

            var rule = _context.RuleSettings.OrderBy(r => r.Id).FirstOrDefault();

            int total = studentRows.Count;
            int needsReview = 0;
            double sumMarks = 0;
            double sumAttendance = 0;
            var flaggedPreview = new List<StudentPerformanceViewRow>();

            foreach (var row in studentRows)
            {
                sumMarks += row.AverageMarksPercentage;
                sumAttendance += row.AttendancePercentage;

                if (row.PerformanceStatus == "Needs Teacher Review")
                {
                    needsReview++;
                    if (flaggedPreview.Count < 8)
                    {
                        flaggedPreview.Add(row);
                    }
                }
            }

            int regularCount = total - needsReview;

            var activePlans = _context.RemedialPlans
                .Include(p => p.Student)
                .Include(p => p.Subject)
                .Where(p => p.Status != "Dismissed")
                .OrderBy(p => p.StartDate)
                .ToList();
            activePlans.Reverse();
            if (activePlans.Count > 5)
            {
                activePlans = activePlans.GetRange(0, 5);
            }

            var model = new DashboardViewModel
            {
                TotalStudents = total,
                NeedsReviewCount = needsReview,
                RegularMonitoringCount = regularCount,
                AverageMarksPercentage = total > 0 ? Math.Round(sumMarks / total, 1) : 0,
                AverageAttendancePercentage = total > 0 ? Math.Round(sumAttendance / total, 1) : 0,
                MarksThreshold = rule?.MarksThreshold ?? 40.0,
                AttendanceThreshold = rule?.AttendanceThreshold ?? 75.0,
                SubjectAverages = subjectRows,
                NeedsReviewPreview = flaggedPreview,
                ActivePlans = activePlans
            };

            // Unit III: Pass summary metadata using ViewBag and ViewData alongside typed ViewModel
            var subjectNames = new List<string>();
            var subjectMarks = new List<double>();
            foreach (var sub in subjectRows)
            {
                subjectNames.Add(sub.SubjectName);
                subjectMarks.Add(Math.Round(sub.AverageMarksPercentage, 1));
            }

            ViewBag.SubjectChartLabels = subjectNames;
            ViewBag.SubjectChartValues = subjectMarks;
            ViewData["LastRefreshed"] = DateTime.Now.ToString("dd MMM yyyy, HH:mm");

            return View(model);
        }

        [AllowAnonymous]
        public IActionResult About()
        {
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
