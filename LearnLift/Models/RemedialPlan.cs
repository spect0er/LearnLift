using System.ComponentModel.DataAnnotations;

namespace LearnLift.Models
{
    // Unit IV: Code First Entity for Remedial Plans and Teacher Review Decisions
    public class RemedialPlan
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Student")]
        public int StudentId { get; set; }
        public Student? Student { get; set; }

        [Display(Name = "Subject")]
        public int? SubjectId { get; set; }
        public Subject? Subject { get; set; }

        [Required]
        [StringLength(300)]
        [Display(Name = "Recommended Activities")]
        public string RecommendedActivities { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Notes { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; } = DateTime.Today;

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Planned"; // Planned, In Progress, Completed, Dismissed

        [StringLength(100)]
        [Display(Name = "Created By")]
        public string CreatedBy { get; set; } = string.Empty;

        [Display(Name = "Created On")]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}
