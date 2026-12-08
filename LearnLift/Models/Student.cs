using System.ComponentModel.DataAnnotations;

namespace LearnLift.Models
{
    // Unit III & IV: Entity model with Data Annotations for Server/Client validation and EF Core Code First
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Roll Number is required.")]
        [StringLength(20, ErrorMessage = "Roll Number cannot exceed 20 characters.")]
        [Display(Name = "Roll Number")]
        public string RollNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Full Name is required.")]
        [StringLength(100, ErrorMessage = "Full Name cannot exceed 100 characters.")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Class / Semester is required.")]
        [StringLength(50, ErrorMessage = "Class / Semester cannot exceed 50 characters.")]
        [Display(Name = "Class / Semester")]
        public string ClassName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Section is required.")]
        [StringLength(10, ErrorMessage = "Section cannot exceed 10 characters.")]
        public string Section { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(120)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Guardian contact is required.")]
        [StringLength(20, ErrorMessage = "Guardian contact cannot exceed 20 characters.")]
        [Display(Name = "Guardian Contact")]
        public string GuardianContact { get; set; } = string.Empty;

        [Display(Name = "Created On")]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public ICollection<RemedialPlan> RemedialPlans { get; set; } = new List<RemedialPlan>();
    }
}
