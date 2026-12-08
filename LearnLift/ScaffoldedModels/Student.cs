using System;
using System.Collections.Generic;

namespace LearnLift.ScaffoldedModels;

public partial class Student
{
    public int Id { get; set; }

    public string RollNo { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string ClassName { get; set; } = null!;

    public string Section { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string GuardianContact { get; set; } = null!;

    public DateTime CreatedOn { get; set; }
}
