using System.ComponentModel.DataAnnotations;

namespace LearnLift.Models
{
    // Unit III: ViewModels for strongly typed forms, lists, and pagination

    public class PaginationViewModel
    {
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public string ControllerName { get; set; } = string.Empty;
        public string ActionName { get; set; } = "Index";
        public string? Search { get; set; }
        public string? ClassFilter { get; set; }
    }

    public class StudentFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Roll Number is required.")]
        [StringLength(20)]
        [Display(Name = "Roll Number")]
        public string RollNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Full Name is required.")]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Class / Semester is required.")]
        [StringLength(50)]
        [Display(Name = "Class / Semester")]
        public string ClassName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Section is required.")]
        [StringLength(10)]
        public string Section { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(120)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Guardian Contact is required.")]
        [StringLength(20)]
        [Display(Name = "Guardian Contact")]
        public string GuardianContact { get; set; } = string.Empty;
    }

    public class StudentListViewModel
    {
        public List<Student> Students { get; set; } = new List<Student>();
        public List<string> AvailableClasses { get; set; } = new List<string>();
        public string? Search { get; set; }
        public string? ClassFilter { get; set; }
        public PaginationViewModel Pagination { get; set; } = new PaginationViewModel();
    }

    public class SubjectFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Subject Code is required.")]
        [StringLength(20)]
        [Display(Name = "Subject Code")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Subject Name is required.")]
        [StringLength(100)]
        [Display(Name = "Subject Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Class / Semester is required.")]
        [StringLength(50)]
        [Display(Name = "Class / Semester")]
        public string Semester { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Description { get; set; }
    }

    public class AssessmentFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a student.")]
        [Display(Name = "Student")]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Please select a subject.")]
        [Display(Name = "Subject")]
        public int SubjectId { get; set; }

        [Required(ErrorMessage = "Assessment type is required.")]
        [StringLength(30)]
        [Display(Name = "Assessment Type")]
        public string AssessmentType { get; set; } = "Quiz";

        [Required]
        [Range(0, 1000, ErrorMessage = "Marks obtained must be 0 or greater.")]
        [MarksNotExceedMax("MaxMarks", ErrorMessage = "Marks obtained cannot exceed maximum marks.")]
        [Display(Name = "Marks Obtained")]
        public double MarksObtained { get; set; }

        [Required]
        [Range(1, 1000, ErrorMessage = "Maximum marks must be at least 1.")]
        [Display(Name = "Maximum Marks")]
        public double MaxMarks { get; set; } = 100;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Assessment Date")]
        public DateTime AssessmentDate { get; set; } = DateTime.Today;

        [StringLength(200)]
        public string? Remarks { get; set; }
    }

    public class BulkAssessmentRowViewModel
    {
        public int StudentId { get; set; }
        public string RollNo { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;

        [Range(0, 1000, ErrorMessage = "Marks must be 0 or greater.")]
        public double? MarksObtained { get; set; }

        [StringLength(200)]
        public string? Remarks { get; set; }
    }

    public class BulkAssessmentEntryViewModel
    {
        [Required]
        [Display(Name = "Class / Semester")]
        public string ClassName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Subject")]
        public int SubjectId { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Assessment Type")]
        public string AssessmentType { get; set; } = "Quiz";

        [Required]
        [Range(1, 1000)]
        [Display(Name = "Maximum Marks")]
        public double MaxMarks { get; set; } = 50;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Assessment Date")]
        public DateTime AssessmentDate { get; set; } = DateTime.Today;

        public List<BulkAssessmentRowViewModel> Rows { get; set; } = new List<BulkAssessmentRowViewModel>();
    }

    public class AttendanceMarkRowViewModel
    {
        public int StudentId { get; set; }
        public string RollNo { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public bool IsPresent { get; set; } = true;
    }

    public class AttendanceMarkViewModel
    {
        [Required]
        [Display(Name = "Class / Semester")]
        public string ClassName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Subject")]
        public int SubjectId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        public List<AttendanceMarkRowViewModel> Rows { get; set; } = new List<AttendanceMarkRowViewModel>();
    }

    public class AttendanceSummaryRow
    {
        public string Label { get; set; } = string.Empty;
        public string SubLabel { get; set; } = string.Empty;
        public int TotalSessions { get; set; }
        public int PresentSessions { get; set; }
        public double Percentage { get; set; }
    }

    public class AttendanceIndexViewModel
    {
        public List<Attendance> Records { get; set; } = new List<Attendance>();
        public List<AttendanceSummaryRow> StudentSummaries { get; set; } = new List<AttendanceSummaryRow>();
        public List<AttendanceSummaryRow> SubjectSummaries { get; set; } = new List<AttendanceSummaryRow>();
        public int? SelectedStudentId { get; set; }
        public int? SelectedSubjectId { get; set; }
        public string? ClassFilter { get; set; }
    }
}
