using LearnLift.Models;

namespace LearnLift.Data
{
    // Unit IV: Startup database seeder (runs only when tables are empty)
    public static class DbSeeder
    {
        public static void Seed(AppDbContext context, IConfiguration configuration)
        {
            // 1. Seed Users (Admin and Teacher)
            if (!context.AppUsers.Any())
            {
                string adminPassword = configuration["SeedAdmin:Password"] ?? "Admin@123";
                string teacherPassword = configuration["SeedTeacher:Password"] ?? "Teacher@123";

                var users = new List<AppUser>
                {
                    new AppUser
                    {
                        Username = "admin",
                        DisplayName = "Dr. Asha Sharma",
                        Email = "admin@campus.edu.example",
                        PasswordHash = PasswordHasher.HashPassword(adminPassword),
                        Role = "Admin",
                        IsActive = true,
                        CreatedOn = DateTime.UtcNow
                    },
                    new AppUser
                    {
                        Username = "teacher",
                        DisplayName = "Prof. Rohan Verma",
                        Email = "teacher@campus.edu.example",
                        PasswordHash = PasswordHasher.HashPassword(teacherPassword),
                        Role = "Teacher",
                        IsActive = true,
                        CreatedOn = DateTime.UtcNow
                    }
                };

                context.AppUsers.AddRange(users);
                context.SaveChanges();
            }

            // 2. Seed RuleSettings (default 40% marks, 75% attendance)
            if (!context.RuleSettings.Any())
            {
                context.RuleSettings.Add(new RuleSetting
                {
                    MarksThreshold = 40.0,
                    AttendanceThreshold = 75.0,
                    UpdatedBy = "System Seed",
                    UpdatedOn = DateTime.UtcNow
                });
                context.SaveChanges();
            }

            // 3. Seed 6 Subjects
            if (!context.Subjects.Any())
            {
                var subjects = new List<Subject>
                {
                    new Subject { Code = "INT402", Name = "Modern Web Programming", Semester = "BCA Sem 5", Description = "ASP.NET Core MVC, EF Core, and Web APIs." },
                    new Subject { Code = "CS501", Name = "Database Management Systems", Semester = "BCA Sem 5", Description = "SQL Server, joins, views, and stored procedures." },
                    new Subject { Code = "CS502", Name = "Computer Networks", Semester = "BCA Sem 5", Description = "OSI model, TCP/IP, routing, and network security." },
                    new Subject { Code = "CS301", Name = "Object Oriented Programming", Semester = "BCA Sem 3", Description = "Classes, inheritance, polymorphism, and exception handling." },
                    new Subject { Code = "CS302", Name = "Data Structures", Semester = "BCA Sem 3", Description = "Arrays, stacks, queues, trees, and sorting algorithms." },
                    new Subject { Code = "CS401", Name = "Software Engineering", Semester = "BSc CS Sem 5", Description = "SDLC, agile practices, testing, and deployment." }
                };

                context.Subjects.AddRange(subjects);
                context.SaveChanges();
            }

            // 4. Seed Learning Resources
            if (!context.LearningResources.Any())
            {
                var allSubjects = context.Subjects.OrderBy(s => s.Id).ToList();
                var resources = new List<LearningResource>();

                foreach (var subj in allSubjects)
                {
                    resources.Add(new LearningResource
                    {
                        Title = $"{subj.Name} - Core Revision Notes",
                        SubjectId = subj.Id,
                        ResourceType = "Notes",
                        ContentOrUrl = $"Summary sheet covering key definitions, diagrams, and solved examples for {subj.Code}.",
                        CreatedOn = DateTime.UtcNow
                    });
                    resources.Add(new LearningResource
                    {
                        Title = $"{subj.Name} - Guided Practice Set",
                        SubjectId = subj.Id,
                        ResourceType = "Practice",
                        ContentOrUrl = $"15 graded practice questions (easy to medium) for {subj.Name}.",
                        CreatedOn = DateTime.UtcNow
                    });
                }

                context.LearningResources.AddRange(resources);
                context.SaveChanges();
            }

            // 5. Seed ~30 Realistic Dummy Students, 3-4 months of Assessments and Attendance
            if (!context.Students.Any())
            {
                var subjects = context.Subjects.OrderBy(s => s.Id).ToList();
                var dummyProfiles = new (string Roll, string Name, string ClassName, string Section, bool NeedsReviewMarks, bool NeedsReviewAttendance)[]
                {
                    // BCA Sem 5 (12 students; 3 deliberately below thresholds)
                    ("BCA501", "Aarav Teststudent", "BCA Sem 5", "A", false, false),
                    ("BCA502", "Diya Sample", "BCA Sem 5", "A", true, false),   // low marks (~31%)
                    ("BCA503", "Kabir Demo", "BCA Sem 5", "A", false, false),
                    ("BCA504", "Meera Mock", "BCA Sem 5", "A", false, true),    // low attendance (~62%)
                    ("BCA505", "Nikhil Placeholder", "BCA Sem 5", "A", false, false),
                    ("BCA506", "Pooja Example", "BCA Sem 5", "A", false, false),
                    ("BCA507", "Riya Learner", "BCA Sem 5", "B", true, true),     // both low (~34%, ~65%)
                    ("BCA508", "Siddharth Alpha", "BCA Sem 5", "B", false, false),
                    ("BCA509", "Tanvi Beta", "BCA Sem 5", "B", false, false),
                    ("BCA510", "Utkarsh Gamma", "BCA Sem 5", "B", false, false),
                    ("BCA511", "Varun Delta", "BCA Sem 5", "B", false, false),
                    ("BCA512", "Zoya Epsilon", "BCA Sem 5", "B", false, false),

                    // BCA Sem 3 (10 students; 2 deliberately below thresholds)
                    ("BCA301", "Ananya Zeta", "BCA Sem 3", "A", false, false),
                    ("BCA302", "Bhavesh Eta", "BCA Sem 3", "A", true, false),   // low marks (~35%)
                    ("BCA303", "Charu Theta", "BCA Sem 3", "A", false, false),
                    ("BCA304", "Devansh Iota", "BCA Sem 3", "A", false, false),
                    ("BCA305", "Esha Kappa", "BCA Sem 3", "A", false, false),
                    ("BCA306", "Farhan Lambda", "BCA Sem 3", "B", false, true),  // low attendance (~67%)
                    ("BCA307", "Gauri Mu", "BCA Sem 3", "B", false, false),
                    ("BCA308", "Harsh Nu", "BCA Sem 3", "B", false, false),
                    ("BCA309", "Ishita Xi", "BCA Sem 3", "B", false, false),
                    ("BCA310", "Jatin Omicron", "BCA Sem 3", "B", false, false),

                    // BSc CS Sem 5 (8 students; 2 deliberately below thresholds)
                    ("BSC501", "Kiran Pi", "BSc CS Sem 5", "A", false, false),
                    ("BSC502", "Lavanya Rho", "BSc CS Sem 5", "A", true, true),  // both low (~32%, ~60%)
                    ("BSC503", "Manav Sigma", "BSc CS Sem 5", "A", false, false),
                    ("BSC504", "Nandini Tau", "BSc CS Sem 5", "A", false, false),
                    ("BSC505", "Omkar Upsilon", "BSc CS Sem 5", "B", true, false), // low marks (~36%)
                    ("BSC506", "Prachi Phi", "BSc CS Sem 5", "B", false, false),
                    ("BSC507", "Qasim Chi", "BSc CS Sem 5", "B", false, false),
                    ("BSC508", "Sneha Psi", "BSc CS Sem 5", "B", false, false)
                };

                var students = new List<Student>();
                int index = 0;
                foreach (var p in dummyProfiles)
                {
                    index++;
                    students.Add(new Student
                    {
                        RollNo = p.Roll,
                        FullName = p.Name,
                        ClassName = p.ClassName,
                        Section = p.Section,
                        Email = $"{p.Roll.ToLowerInvariant()}@student.edu.example",
                        GuardianContact = $"98000{10000 + index}",
                        CreatedOn = DateTime.UtcNow.AddMonths(-4)
                    });
                }

                context.Students.AddRange(students);
                context.SaveChanges();

                // Map subjects per class (or use 3 core subjects per student so averages are clear)
                var assessments = new List<Assessment>();
                var attendances = new List<Attendance>();
                var baseDate = DateTime.Today.AddMonths(-4);
                var assessmentTypes = new[] { "Quiz", "Assignment", "Midterm", "Final" };

                for (int sIdx = 0; sIdx < students.Count; sIdx++)
                {
                    var student = students[sIdx];
                    var profile = dummyProfiles[sIdx];

                    // Pick 3 subjects relevant to the student
                    var studentSubjects = subjects.Where(sub => sub.Semester == student.ClassName).ToList();
                    if (studentSubjects.Count < 2)
                    {
                        studentSubjects = subjects.Take(3).ToList();
                    }
                    else if (studentSubjects.Count < 3)
                    {
                        studentSubjects.Add(subjects[0]);
                    }

                    // 4 monthly assessments per subject (across 4 months)
                    foreach (var subj in studentSubjects)
                    {
                        for (int m = 0; m < 4; m++)
                        {
                            double maxMarks = (m == 0 || m == 1) ? 50.0 : 100.0;
                            double pct;
                            if (profile.NeedsReviewMarks)
                            {
                                // ~28% to 37%
                                pct = 28.0 + ((sIdx + m * 3) % 10);
                            }
                            else
                            {
                                // ~58% to 88%
                                pct = 58.0 + ((sIdx * 5 + m * 7) % 30);
                            }

                            double obtained = Math.Round(maxMarks * pct / 100.0, 1);

                            assessments.Add(new Assessment
                            {
                                StudentId = student.Id,
                                SubjectId = subj.Id,
                                AssessmentType = assessmentTypes[m],
                                MarksObtained = obtained,
                                MaxMarks = maxMarks,
                                AssessmentDate = baseDate.AddDays(m * 28 + (sIdx % 5)),
                                Remarks = profile.NeedsReviewMarks ? "Needs guided revision" : "Consistent effort"
                            });
                        }

                        // 12 attendance dates per subject across 3-4 months
                        for (int d = 0; d < 12; d++)
                        {
                            bool isPresent;
                            if (profile.NeedsReviewAttendance)
                            {
                                // 7 or 8 out of 12 => ~58% - 66%
                                isPresent = (d % 3 != 0);
                            }
                            else
                            {
                                // 10 or 11 out of 12 => ~83% - 92%
                                isPresent = (d != 5 && (d != 10 || sIdx % 2 == 0));
                            }

                            attendances.Add(new Attendance
                            {
                                StudentId = student.Id,
                                SubjectId = subj.Id,
                                Date = baseDate.AddDays(d * 9 + 1),
                                IsPresent = isPresent
                            });
                        }
                    }
                }

                context.Assessments.AddRange(assessments);
                context.Attendances.AddRange(attendances);
                context.SaveChanges();

                // Add 2 sample Remedial Plans so the Plans & Progress tracking pages have rich initial data
                var secondStudent = students[1]; // Diya Sample
                var fourthStudent = students[3]; // Meera Mock
                context.RemedialPlans.AddRange(
                    new RemedialPlan
                    {
                        StudentId = secondStudent.Id,
                        SubjectId = subjects[0].Id,
                        RecommendedActivities = "Revision Notes, Practice Questions",
                        Notes = "Scheduled weekly concept review on MVC routing and model binding.",
                        StartDate = DateTime.Today.AddDays(-25),
                        Status = "In Progress",
                        CreatedBy = "Prof. Rohan Verma",
                        CreatedOn = DateTime.UtcNow.AddDays(-25)
                    },
                    new RemedialPlan
                    {
                        StudentId = fourthStudent.Id,
                        SubjectId = subjects[1].Id,
                        RecommendedActivities = "Extra Teaching Session",
                        Notes = "Catch-up lab session for missed SQL Server join workshops.",
                        StartDate = DateTime.Today.AddDays(-14),
                        Status = "Planned",
                        CreatedBy = "Prof. Rohan Verma",
                        CreatedOn = DateTime.UtcNow.AddDays(-14)
                    }
                );
                context.SaveChanges();
            }
        }
    }
}
