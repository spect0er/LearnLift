using Microsoft.EntityFrameworkCore;
using LearnLift.Models;

namespace LearnLift.Data
{
    // Unit IV: Code First Entity Framework Core DbContext
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students => Set<Student>();
        public DbSet<Subject> Subjects => Set<Subject>();
        public DbSet<Assessment> Assessments => Set<Assessment>();
        public DbSet<Attendance> Attendances => Set<Attendance>();
        public DbSet<RemedialPlan> RemedialPlans => Set<RemedialPlan>();
        public DbSet<LearningResource> LearningResources => Set<LearningResource>();
        public DbSet<AppUser> AppUsers => Set<AppUser>();
        public DbSet<RuleSetting> RuleSettings => Set<RuleSetting>();

        // Unit V: Keyless DbSets for SQL Server Views and Stored Procedures
        public DbSet<StudentPerformanceViewRow> StudentPerformanceView => Set<StudentPerformanceViewRow>();
        public DbSet<SubjectAverageViewRow> SubjectAverageView => Set<SubjectAverageViewRow>();
        public DbSet<StudentProgressRow> StudentProgressRows => Set<StudentProgressRow>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unit V: Unique index constraints
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.RollNo)
                .IsUnique();

            modelBuilder.Entity<Subject>()
                .HasIndex(s => s.Code)
                .IsUnique();

            modelBuilder.Entity<AppUser>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // Unit V: Check constraints on Assessments and RuleSettings
            modelBuilder.Entity<Assessment>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Assessment_MarksObtained", "[MarksObtained] >= 0 AND [MarksObtained] <= [MaxMarks]");
                    t.HasCheckConstraint("CK_Assessment_MaxMarks", "[MaxMarks] > 0");
                });

            modelBuilder.Entity<RuleSetting>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint("CK_RuleSetting_Thresholds", "[MarksThreshold] >= 1 AND [MarksThreshold] <= 100 AND [AttendanceThreshold] >= 1 AND [AttendanceThreshold] <= 100");
                });

            // Foreign key delete behavior to avoid SQL Server multiple cascade paths
            modelBuilder.Entity<RemedialPlan>()
                .HasOne(p => p.Student)
                .WithMany(s => s.RemedialPlans)
                .HasForeignKey(p => p.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RemedialPlan>()
                .HasOne(p => p.Subject)
                .WithMany()
                .HasForeignKey(p => p.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            // Unit V: Map SQL Server Views and Stored Procedure result type
            modelBuilder.Entity<StudentPerformanceViewRow>()
                .HasNoKey()
                .ToView("vw_StudentPerformance");

            modelBuilder.Entity<SubjectAverageViewRow>()
                .HasNoKey()
                .ToView("vw_SubjectAverage");

            modelBuilder.Entity<StudentProgressRow>()
                .HasNoKey()
                .ToView(null);
        }
    }
}
