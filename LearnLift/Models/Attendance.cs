using System.ComponentModel.DataAnnotations;

namespace LearnLift.Models
{
    // Unit IV: Code First Entity for Attendance
    public class Attendance
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Student")]
        public int StudentId { get; set; }
        public Student? Student { get; set; }

        [Required]
        [Display(Name = "Subject")]
        public int SubjectId { get; set; }
        public Subject? Subject { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        [Display(Name = "Present")]
        public bool IsPresent { get; set; }
    }
}
