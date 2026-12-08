IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075332_InitialCreate'
)
BEGIN
    CREATE TABLE [AppUsers] (
        [Id] int NOT NULL IDENTITY,
        [Username] nvarchar(50) NOT NULL,
        [DisplayName] nvarchar(100) NOT NULL,
        [Email] nvarchar(120) NOT NULL,
        [PasswordHash] nvarchar(500) NOT NULL,
        [Role] nvarchar(20) NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedOn] datetime2 NOT NULL,
        CONSTRAINT [PK_AppUsers] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075332_InitialCreate'
)
BEGIN
    CREATE TABLE [RuleSettings] (
        [Id] int NOT NULL IDENTITY,
        [MarksThreshold] float NOT NULL,
        [AttendanceThreshold] float NOT NULL,
        [UpdatedBy] nvarchar(100) NOT NULL,
        [UpdatedOn] datetime2 NOT NULL,
        CONSTRAINT [PK_RuleSettings] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_RuleSetting_Thresholds] CHECK ([MarksThreshold] >= 1 AND [MarksThreshold] <= 100 AND [AttendanceThreshold] >= 1 AND [AttendanceThreshold] <= 100)
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075332_InitialCreate'
)
BEGIN
    CREATE TABLE [Students] (
        [Id] int NOT NULL IDENTITY,
        [RollNo] nvarchar(20) NOT NULL,
        [FullName] nvarchar(100) NOT NULL,
        [ClassName] nvarchar(50) NOT NULL,
        [Section] nvarchar(10) NOT NULL,
        [Email] nvarchar(120) NOT NULL,
        [GuardianContact] nvarchar(20) NOT NULL,
        [CreatedOn] datetime2 NOT NULL,
        CONSTRAINT [PK_Students] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075332_InitialCreate'
)
BEGIN
    CREATE TABLE [Subjects] (
        [Id] int NOT NULL IDENTITY,
        [Code] nvarchar(20) NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [Semester] nvarchar(50) NOT NULL,
        [Description] nvarchar(300) NULL,
        CONSTRAINT [PK_Subjects] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075332_InitialCreate'
)
BEGIN
    CREATE TABLE [Assessments] (
        [Id] int NOT NULL IDENTITY,
        [StudentId] int NOT NULL,
        [SubjectId] int NOT NULL,
        [AssessmentType] nvarchar(30) NOT NULL,
        [MarksObtained] float NOT NULL,
        [MaxMarks] float NOT NULL,
        [AssessmentDate] datetime2 NOT NULL,
        [Remarks] nvarchar(200) NULL,
        CONSTRAINT [PK_Assessments] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Assessment_MarksObtained] CHECK ([MarksObtained] >= 0 AND [MarksObtained] <= [MaxMarks]),
        CONSTRAINT [CK_Assessment_MaxMarks] CHECK ([MaxMarks] > 0),
        CONSTRAINT [FK_Assessments_Students_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [Students] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Assessments_Subjects_SubjectId] FOREIGN KEY ([SubjectId]) REFERENCES [Subjects] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075332_InitialCreate'
)
BEGIN
    CREATE TABLE [Attendances] (
        [Id] int NOT NULL IDENTITY,
        [StudentId] int NOT NULL,
        [SubjectId] int NOT NULL,
        [Date] datetime2 NOT NULL,
        [IsPresent] bit NOT NULL,
        CONSTRAINT [PK_Attendances] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Attendances_Students_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [Students] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Attendances_Subjects_SubjectId] FOREIGN KEY ([SubjectId]) REFERENCES [Subjects] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075332_InitialCreate'
)
BEGIN
    CREATE TABLE [LearningResources] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(150) NOT NULL,
        [SubjectId] int NOT NULL,
        [ResourceType] nvarchar(30) NOT NULL,
        [ContentOrUrl] nvarchar(1000) NOT NULL,
        [CreatedOn] datetime2 NOT NULL,
        CONSTRAINT [PK_LearningResources] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LearningResources_Subjects_SubjectId] FOREIGN KEY ([SubjectId]) REFERENCES [Subjects] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075332_InitialCreate'
)
BEGIN
    CREATE TABLE [RemedialPlans] (
        [Id] int NOT NULL IDENTITY,
        [StudentId] int NOT NULL,
        [SubjectId] int NULL,
        [RecommendedActivities] nvarchar(300) NOT NULL,
        [Notes] nvarchar(1000) NULL,
        [StartDate] datetime2 NOT NULL,
        [Status] nvarchar(30) NOT NULL,
        [CreatedBy] nvarchar(100) NOT NULL,
        [CreatedOn] datetime2 NOT NULL,
        CONSTRAINT [PK_RemedialPlans] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RemedialPlans_Students_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [Students] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_RemedialPlans_Subjects_SubjectId] FOREIGN KEY ([SubjectId]) REFERENCES [Subjects] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075332_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_AppUsers_Username] ON [AppUsers] ([Username]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075332_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Assessments_StudentId] ON [Assessments] ([StudentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075332_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Assessments_SubjectId] ON [Assessments] ([SubjectId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075332_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Attendances_StudentId] ON [Attendances] ([StudentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075332_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Attendances_SubjectId] ON [Attendances] ([SubjectId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075332_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LearningResources_SubjectId] ON [LearningResources] ([SubjectId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075332_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RemedialPlans_StudentId] ON [RemedialPlans] ([StudentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075332_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RemedialPlans_SubjectId] ON [RemedialPlans] ([SubjectId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075332_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Students_RollNo] ON [Students] ([RollNo]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075332_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Subjects_Code] ON [Subjects] ([Code]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075332_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261203075332_InitialCreate', N'8.0.11');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075349_AddSqlViewsAndProcedures'
)
BEGIN

    CREATE OR ALTER VIEW dbo.vw_StudentPerformance
    AS
    SELECT
        s.Id AS StudentId,
        s.RollNo,
        s.FullName,
        s.ClassName,
        s.Section,
        CAST(COALESCE(m.AvgMarksPct, 0.0) AS FLOAT) AS AverageMarksPercentage,
        CAST(COALESCE(a.AttendancePct, 0.0) AS FLOAT) AS AttendancePercentage,
        CASE
            WHEN (m.AvgMarksPct IS NOT NULL AND m.AvgMarksPct < COALESCE(r.MarksThreshold, 40.0))
              OR (a.AttendancePct IS NOT NULL AND a.AttendancePct < COALESCE(r.AttendanceThreshold, 75.0))
            THEN 'Needs Teacher Review'
            ELSE 'Regular Monitoring'
        END AS PerformanceStatus
    FROM dbo.Students s
    LEFT JOIN (
        SELECT
            StudentId,
            CASE
                WHEN SUM(MaxMarks) > 0 THEN (SUM(MarksObtained) * 100.0 / SUM(MaxMarks))
                ELSE 0.0
            END AS AvgMarksPct
        FROM dbo.Assessments
        GROUP BY StudentId
    ) m ON s.Id = m.StudentId
    LEFT JOIN (
        SELECT
            StudentId,
            CASE
                WHEN COUNT(*) > 0 THEN (SUM(CASE WHEN IsPresent = 1 THEN 1 ELSE 0 END) * 100.0 / COUNT(*))
                ELSE 0.0
            END AS AttendancePct
        FROM dbo.Attendances
        GROUP BY StudentId
    ) a ON s.Id = a.StudentId
    OUTER APPLY (
        SELECT TOP 1 MarksThreshold, AttendanceThreshold
        FROM dbo.RuleSettings
        ORDER BY Id DESC
    ) r;

END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075349_AddSqlViewsAndProcedures'
)
BEGIN

    CREATE OR ALTER VIEW dbo.vw_SubjectAverage
    AS
    SELECT
        sub.Id AS SubjectId,
        sub.Code AS SubjectCode,
        sub.Name AS SubjectName,
        sub.Semester,
        COALESCE(m.AssessmentCount, 0) AS AssessmentCount,
        CAST(COALESCE(m.AvgMarksPct, 0.0) AS FLOAT) AS AverageMarksPercentage,
        CAST(COALESCE(a.AttendancePct, 0.0) AS FLOAT) AS AttendancePercentage
    FROM dbo.Subjects sub
    LEFT JOIN (
        SELECT
            SubjectId,
            COUNT(*) AS AssessmentCount,
            CASE
                WHEN SUM(MaxMarks) > 0 THEN (SUM(MarksObtained) * 100.0 / SUM(MaxMarks))
                ELSE 0.0
            END AS AvgMarksPct
        FROM dbo.Assessments
        GROUP BY SubjectId
    ) m ON sub.Id = m.SubjectId
    LEFT JOIN (
        SELECT
            SubjectId,
            CASE
                WHEN COUNT(*) > 0 THEN (SUM(CASE WHEN IsPresent = 1 THEN 1 ELSE 0 END) * 100.0 / COUNT(*))
                ELSE 0.0
            END AS AttendancePct
        FROM dbo.Attendances
        GROUP BY SubjectId
    ) a ON sub.Id = a.SubjectId;

END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075349_AddSqlViewsAndProcedures'
)
BEGIN

    CREATE OR ALTER PROCEDURE dbo.sp_GetStudentsNeedingReview
        @MarksThreshold FLOAT,
        @AttendanceThreshold FLOAT
    AS
    BEGIN
        SET NOCOUNT ON;

        SELECT
            s.Id AS StudentId,
            s.RollNo,
            s.FullName,
            s.ClassName,
            s.Section,
            CAST(COALESCE(m.AvgMarksPct, 0.0) AS FLOAT) AS AverageMarksPercentage,
            CAST(COALESCE(a.AttendancePct, 0.0) AS FLOAT) AS AttendancePercentage,
            CAST('Needs Teacher Review' AS NVARCHAR(50)) AS PerformanceStatus
        FROM dbo.Students s
        LEFT JOIN (
            SELECT
                StudentId,
                CASE
                    WHEN SUM(MaxMarks) > 0 THEN (SUM(MarksObtained) * 100.0 / SUM(MaxMarks))
                    ELSE 0.0
                END AS AvgMarksPct
            FROM dbo.Assessments
            GROUP BY StudentId
        ) m ON s.Id = m.StudentId
        LEFT JOIN (
            SELECT
                StudentId,
                CASE
                    WHEN COUNT(*) > 0 THEN (SUM(CASE WHEN IsPresent = 1 THEN 1 ELSE 0 END) * 100.0 / COUNT(*))
                    ELSE 0.0
                END AS AttendancePct
            FROM dbo.Attendances
            GROUP BY StudentId
        ) a ON s.Id = a.StudentId
        WHERE (m.AvgMarksPct IS NOT NULL AND m.AvgMarksPct < @MarksThreshold)
           OR (a.AttendancePct IS NOT NULL AND a.AttendancePct < @AttendanceThreshold)
        ORDER BY AverageMarksPercentage ASC, AttendancePercentage ASC;
    END;

END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075349_AddSqlViewsAndProcedures'
)
BEGIN

    CREATE OR ALTER PROCEDURE dbo.sp_AddAssessment
        @StudentId INT,
        @SubjectId INT,
        @AssessmentType NVARCHAR(30),
        @MarksObtained FLOAT,
        @MaxMarks FLOAT,
        @AssessmentDate DATETIME2,
        @Remarks NVARCHAR(200) = NULL
    AS
    BEGIN
        SET NOCOUNT ON;

        IF @MaxMarks <= 0
        BEGIN
            THROW 50001, 'Maximum marks must be greater than zero.', 1;
        END

        IF @MarksObtained < 0 OR @MarksObtained > @MaxMarks
        BEGIN
            THROW 50002, 'Marks obtained must be between 0 and maximum marks.', 1;
        END

        INSERT INTO dbo.Assessments (StudentId, SubjectId, AssessmentType, MarksObtained, MaxMarks, AssessmentDate, Remarks)
        VALUES (@StudentId, @SubjectId, @AssessmentType, @MarksObtained, @MaxMarks, @AssessmentDate, @Remarks);

        SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewAssessmentId;
    END;

END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075349_AddSqlViewsAndProcedures'
)
BEGIN

    CREATE OR ALTER PROCEDURE dbo.sp_GetStudentProgress
        @StudentId INT
    AS
    BEGIN
        SET NOCOUNT ON;

        SELECT
            a.Id AS AssessmentId,
            sub.Name AS SubjectName,
            a.AssessmentType,
            CAST(a.MarksObtained AS FLOAT) AS MarksObtained,
            CAST(a.MaxMarks AS FLOAT) AS MaxMarks,
            CAST(CASE WHEN a.MaxMarks > 0 THEN (a.MarksObtained * 100.0 / a.MaxMarks) ELSE 0.0 END AS FLOAT) AS Percentage,
            a.AssessmentDate
        FROM dbo.Assessments a
        INNER JOIN dbo.Subjects sub ON a.SubjectId = sub.Id
        WHERE a.StudentId = @StudentId
        ORDER BY a.AssessmentDate ASC, a.Id ASC;
    END;

END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203075349_AddSqlViewsAndProcedures'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261203075349_AddSqlViewsAndProcedures', N'8.0.11');
END;
GO

COMMIT;
GO

