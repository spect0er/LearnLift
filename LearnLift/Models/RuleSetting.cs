using System.ComponentModel.DataAnnotations;

namespace LearnLift.Models
{
    // Unit IV: Code First Entity for Configurable Rule Thresholds
    public class RuleSetting
    {
        public int Id { get; set; }

        [Required]
        [Range(1, 100, ErrorMessage = "Marks threshold must be between 1 and 100.")]
        [Display(Name = "Marks Threshold (%)")]
        public double MarksThreshold { get; set; } = 40.0;

        [Required]
        [Range(1, 100, ErrorMessage = "Attendance threshold must be between 1 and 100.")]
        [Display(Name = "Attendance Threshold (%)")]
        public double AttendanceThreshold { get; set; } = 75.0;

        [StringLength(100)]
        public string UpdatedBy { get; set; } = "System";

        public DateTime UpdatedOn { get; set; } = DateTime.UtcNow;
    }
}
