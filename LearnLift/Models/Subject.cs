using System.ComponentModel.DataAnnotations;

namespace LearnLift.Models
{
    // Unit IV: Code First Entity for Subjects
    public class Subject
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

        public ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public ICollection<LearningResource> LearningResources { get; set; } = new List<LearningResource>();
    }
}
