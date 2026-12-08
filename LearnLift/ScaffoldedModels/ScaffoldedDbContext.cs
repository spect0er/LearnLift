using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace LearnLift.ScaffoldedModels;

public partial class ScaffoldedDbContext : DbContext
{
    public ScaffoldedDbContext(DbContextOptions<ScaffoldedDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<VwSubjectAverage> VwSubjectAverages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasIndex(e => e.RollNo, "IX_Students_RollNo").IsUnique();

            entity.Property(e => e.ClassName).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(120);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.GuardianContact).HasMaxLength(20);
            entity.Property(e => e.RollNo).HasMaxLength(20);
            entity.Property(e => e.Section).HasMaxLength(10);
        });

        modelBuilder.Entity<VwSubjectAverage>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_SubjectAverage");

            entity.Property(e => e.Semester).HasMaxLength(50);
            entity.Property(e => e.SubjectCode).HasMaxLength(20);
            entity.Property(e => e.SubjectName).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
