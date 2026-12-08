using System;
using System.Collections.Generic;

namespace LearnLift.ScaffoldedModels;

public partial class VwSubjectAverage
{
    public int SubjectId { get; set; }

    public string SubjectCode { get; set; } = null!;

    public string SubjectName { get; set; } = null!;

    public string Semester { get; set; } = null!;

    public int? AssessmentCount { get; set; }

    public double? AverageMarksPercentage { get; set; }

    public double? AttendancePercentage { get; set; }
}
