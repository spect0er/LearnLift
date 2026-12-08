using System.ComponentModel.DataAnnotations;

namespace LearnLift.Models
{
    // Unit III: Custom Server-Side Validation Attribute
    public class MarksNotExceedMaxAttribute : ValidationAttribute
    {
        private readonly string _maxMarksPropertyName;

        public MarksNotExceedMaxAttribute(string maxMarksPropertyName)
        {
            _maxMarksPropertyName = maxMarksPropertyName;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return ValidationResult.Success;
            }

            var maxProperty = validationContext.ObjectType.GetProperty(_maxMarksPropertyName);
            if (maxProperty == null)
            {
                return new ValidationResult($"Unknown property: {_maxMarksPropertyName}");
            }

            var maxValueObj = maxProperty.GetValue(validationContext.ObjectInstance);
            if (maxValueObj == null)
            {
                return ValidationResult.Success;
            }

            double obtained = Convert.ToDouble(value);
            double maxMarks = Convert.ToDouble(maxValueObj);

            if (obtained > maxMarks)
            {
                return new ValidationResult(ErrorMessage ?? "Marks obtained cannot be greater than maximum marks.");
            }

            return ValidationResult.Success;
        }
    }

    // Unit IV: Code First Entity for Student Assessments / Marks
    public class Assessment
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
}
