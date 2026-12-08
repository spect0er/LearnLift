using System.ComponentModel.DataAnnotations;

namespace LearnLift.Models
{
    // Unit IV: Code First Entity for Learning Resources
    public class LearningResource
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Subject")]
        public int SubjectId { get; set; }
        public Subject? Subject { get; set; }

        [Required(ErrorMessage = "Resource type is required.")]
        [StringLength(30)]
        [Display(Name = "Resource Type")]
        public string ResourceType { get; set; } = "Notes"; // Notes, Practice, Video Link

        [Required(ErrorMessage = "Content or URL is required.")]
        [StringLength(1000)]
        [Display(Name = "Content or Link")]
        public string ContentOrUrl { get; set; } = string.Empty;

        [Display(Name = "Created On")]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}
