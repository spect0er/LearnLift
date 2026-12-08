using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using LearnLift.Data;
using LearnLift.Models;
using LearnLift.Services;

namespace LearnLift.Controllers
{
    // Unit III, IV & Practicals: Reports, Printable Views, CSV Export, and File I/O Import
    [Authorize]
    public class ReportsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IReportService _reportService;
        private readonly IPerformanceAnalyzer _analyzer;

        public ReportsController(
            AppDbContext context,
            IReportService reportService,
            IPerformanceAnalyzer analyzer)
        {
            _context = context;
            _reportService = reportService;
            _analyzer = analyzer;
        }

        public IActionResult Index()
        {
            var students = _context.Students.OrderBy(s => s.RollNo).ToList();
            ViewBag.Students = new SelectList(students, "Id", "FullName");
            return View();
        }

        // GET: /Reports/ClassReport?className=...
        public IActionResult ClassReport(string? className)
        {
            var model = _reportService.BuildClassReport(className);
            ViewBag.Classes = new SelectList(model.AvailableClasses, className);
            return View(model);
        }

        // GET: /Reports/StudentReport/5
        public IActionResult StudentReport(int id)
        {
            var analysis = _analyzer.AnalyzeStudent(id);
            if (analysis == null)
            {
                TempData["ErrorMessage"] = "Student not found.";
                return RedirectToAction(nameof(Index));
            }

            var student = _context.Students.FirstOrDefault(s => s.Id == id);
            var plans = _context.RemedialPlans
                .Where(p => p.StudentId == id)
                .OrderBy(p => p.StartDate)
                .ToList();

            ViewBag.Student = student;
            ViewBag.Plans = plans;
            return View(analysis);
        }

        // GET: /Reports/ExportClassCsv?className=...
        public IActionResult ExportClassCsv(string? className)
        {
            byte[] csvBytes = _reportService.GenerateClassCsv(className);
            string safeName = string.IsNullOrWhiteSpace(className) ? "all-classes" : className.Replace(" ", "-");
            string fileName = $"class-report-{safeName}-{DateTime.Now:yyyyMMdd}.csv";
            return File(csvBytes, "text/csv", fileName);
        }

        // GET: /Reports/ImportMarks (Admin only)
        [Authorize(Roles = "Admin")]
        public IActionResult ImportMarks()
        {
            return View(new MarksImportViewModel());
        }

        // POST: /Reports/ImportMarks (Admin only, File Read/Write practical)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult ImportMarks(IFormFile? uploadedFile)
        {
            if (uploadedFile == null || uploadedFile.Length == 0)
            {
                TempData["ErrorMessage"] = "Please choose a CSV or TXT file to upload.";
                return View(new MarksImportViewModel());
            }

            string ext = Path.GetExtension(uploadedFile.FileName).ToLowerInvariant();
            if (ext != ".csv" && ext != ".txt")
            {
                TempData["ErrorMessage"] = "Only .csv or .txt files are supported.";
                return View(new MarksImportViewModel());
            }

            string userDisplay = HttpContext.Session.GetString("DisplayName") ?? User.Identity?.Name ?? "Admin";

            using var stream = uploadedFile.OpenReadStream();
            var result = _reportService.ImportMarksFromStream(stream, uploadedFile.FileName, userDisplay);

            if (result.RowsImported > 0)
            {
                TempData["SuccessMessage"] = $"Import finished: {result.RowsImported} row(s) imported, {result.RowsRejected} rejected.";
            }
            else
            {
                TempData["ErrorMessage"] = $"No rows were imported ({result.RowsRejected} rejected). See details below.";
            }

            return View(result);
        }

        // GET: /Reports/DownloadSampleCsv
        [Authorize(Roles = "Admin")]
        public IActionResult DownloadSampleCsv()
        {
            var sb = new StringBuilder();
            sb.AppendLine("RollNo,SubjectCode,AssessmentType,MarksObtained,MaxMarks,Date");
            sb.AppendLine("BCA501,INT402,Quiz,42,50,2026-11-20");
            sb.AppendLine("BCA502,INT402,Quiz,16,50,2026-11-20");
            sb.AppendLine("INVALID_ROLL,INT402,Quiz,25,50,2026-11-20");
            return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", "sample-marks-import.csv");
        }
    }
}
