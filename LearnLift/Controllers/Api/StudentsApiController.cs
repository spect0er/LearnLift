using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LearnLift.Data;
using LearnLift.Models;
using LearnLift.Services;

namespace LearnLift.Controllers.Api
{
    // Unit VI: ASP.NET Core Web API with Attribute Routing and REST CRUD status codes
    [ApiController]
    [Route("api/students")]
    public class StudentsApiController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IPerformanceAnalyzer _analyzer;

        public StudentsApiController(AppDbContext context, IPerformanceAnalyzer analyzer)
        {
            _context = context;
            _analyzer = analyzer;
        }

        // GET: api/students
        [HttpGet]
        public ActionResult<List<StudentDto>> GetAll()
        {
            var students = _context.Students.OrderBy(s => s.RollNo).ToList();
            var dtos = new List<StudentDto>();
            foreach (var s in students)
            {
                dtos.Add(MapToDto(s));
            }
            return Ok(dtos);
        }

        // GET: api/students/5
        [HttpGet("{id}")]
        public ActionResult<StudentDto> GetById(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound(new { error = $"Student with ID {id} not found." });
            }

            return Ok(MapToDto(student));
        }

        // GET: api/students/5/analysis
        [HttpGet("{id}/analysis")]
        public ActionResult<StudentAnalysisDto> GetAnalysis(int id)
        {
            var analysis = _analyzer.AnalyzeStudent(id);
            if (analysis == null)
            {
                return NotFound(new { error = $"Student with ID {id} not found." });
            }

            var focusList = new List<string>();
            foreach (var sub in analysis.FocusSubjects)
            {
                focusList.Add($"{sub.SubjectCode} - {sub.SubjectName} ({sub.MarksPercentage:0.0}%)");
            }

            var dto = new StudentAnalysisDto
            {
                StudentId = analysis.StudentId,
                RollNo = analysis.RollNo,
                FullName = analysis.FullName,
                ClassName = analysis.ClassName,
                MarksPercentage = analysis.MarksPercentage,
                AttendancePercentage = analysis.AttendancePercentage,
                MarksThreshold = analysis.MarksThreshold,
                AttendanceThreshold = analysis.AttendanceThreshold,
                Status = analysis.Status,
                NeedsReview = analysis.NeedsReview,
                Reasons = analysis.Reasons,
                FocusSubjects = focusList
            };

            return Ok(dto);
        }

        // POST: api/students
        [HttpPost]
        [Authorize]
        public ActionResult<StudentDto> Create([FromBody] StudentCreateUpdateDto input)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            string normalizedRoll = input.RollNo.Trim().ToUpper();
            var existing = _context.Students.FirstOrDefault(s => s.RollNo.ToUpper() == normalizedRoll);
            if (existing != null)
            {
                return BadRequest(new { error = $"A student with RollNo '{normalizedRoll}' already exists." });
            }

            var student = new Student
            {
                RollNo = normalizedRoll,
                FullName = input.FullName.Trim(),
                ClassName = input.ClassName.Trim(),
                Section = input.Section.Trim().ToUpper(),
                Email = input.Email.Trim(),
                GuardianContact = input.GuardianContact.Trim(),
                CreatedOn = DateTime.UtcNow
            };

            _context.Students.Add(student);
            _context.SaveChanges();

            var dto = MapToDto(student);
            return CreatedAtAction(nameof(GetById), new { id = student.Id }, dto);
        }

        // PUT: api/students/5
        [HttpPut("{id}")]
        [Authorize]
        public IActionResult Update(int id, [FromBody] StudentCreateUpdateDto input)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var student = _context.Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound(new { error = $"Student with ID {id} not found." });
            }

            string normalizedRoll = input.RollNo.Trim().ToUpper();
            var duplicate = _context.Students.FirstOrDefault(s => s.RollNo.ToUpper() == normalizedRoll && s.Id != id);
            if (duplicate != null)
            {
                return BadRequest(new { error = $"RollNo '{normalizedRoll}' belongs to another student." });
            }

            student.RollNo = normalizedRoll;
            student.FullName = input.FullName.Trim();
            student.ClassName = input.ClassName.Trim();
            student.Section = input.Section.Trim().ToUpper();
            student.Email = input.Email.Trim();
            student.GuardianContact = input.GuardianContact.Trim();

            _context.SaveChanges();
            return NoContent();
        }

        // DELETE: api/students/5
        [HttpDelete("{id}")]
        [Authorize]
        public IActionResult Delete(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound(new { error = $"Student with ID {id} not found." });
            }

            _context.Students.Remove(student);
            _context.SaveChanges();
            return NoContent();
        }

        private static StudentDto MapToDto(Student s)
        {
            return new StudentDto
            {
                Id = s.Id,
                RollNo = s.RollNo,
                FullName = s.FullName,
                ClassName = s.ClassName,
                Section = s.Section,
                Email = s.Email,
                GuardianContact = s.GuardianContact,
                CreatedOn = s.CreatedOn
            };
        }
    }
}
