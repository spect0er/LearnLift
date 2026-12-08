using System.ComponentModel.DataAnnotations;

namespace LearnLift.Models
{
    // Unit VI: DTO classes for ASP.NET Core Web API (never return EF entities directly)

    public class StudentDto
    {
        public int Id { get; set; }
        public string RollNo { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public string Section { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string GuardianContact { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; }
    }

    public class StudentCreateUpdateDto
    {
        [Required]
        [StringLength(20)]
        public string RollNo { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string ClassName { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string Section { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(120)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string GuardianContact { get; set; } = string.Empty;
    }

    public class StudentAnalysisDto
    {
        public int StudentId { get; set; }
        public string RollNo { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public double MarksPercentage { get; set; }
        public double AttendancePercentage { get; set; }
        public double MarksThreshold { get; set; }
        public double AttendanceThreshold { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool NeedsReview { get; set; }
        public List<string> Reasons { get; set; } = new List<string>();
        public List<string> FocusSubjects { get; set; } = new List<string>();
    }

    public class ApiLoginDto
    {
        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
