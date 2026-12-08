using System.ComponentModel.DataAnnotations;
using LearnLift.Services;

namespace LearnLift.Models
{
    public class ReviewStudentViewModel
    {
        public StudentAnalysisResult Analysis { get; set; } = new StudentAnalysisResult();

        [Required]
        public int StudentId { get; set; }

        [Display(Name = "Focus Subject")]
        public int? SelectedSubjectId { get; set; }

        public List<string> SelectedActivities { get; set; } = new List<string>();

        [StringLength(1000)]
        [Display(Name = "Teacher Notes / Action Plan")]
        public string? Notes { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; } = DateTime.Today;

        [Required]
        public string Status { get; set; } = "Planned";

        [StringLength(1000)]
        [Display(Name = "Reason for Dismissing Flag")]
        public string? DismissalNote { get; set; }

        public List<LearningResource> MatchingResources { get; set; } = new List<LearningResource>();
    }

    public class RemedialPlanFormViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Student")]
        public int StudentId { get; set; }

        [Required]
        [Display(Name = "Subject")]
        public int SubjectId { get; set; }

        public List<string> SelectedActivities { get; set; } = new List<string>();

        [StringLength(1000)]
        public string? Notes { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; } = DateTime.Today;

        [Required]
        public string Status { get; set; } = "Planned";
    }
}
