# LearnLift — Complete Project Notes & Study Guide

**Project Name:** LearnLift (*Slow Learner Identification and Personalized Remedial Learning System*)  
**Course:** INT402 — Modern Web Programming Tools and Techniques  
**Tech Stack:** .NET 8 (LTS) · C# 12 · ASP.NET Core MVC · Entity Framework Core 8 · SQL Server · Bootstrap 5 · Chart.js · Web API + Postman

---

## 1. What Is This Project?

**LearnLift** is a web-based academic monitoring and remedial support platform built for teachers and academic coordinators. It enables educators to:
1. Maintain student profiles, subjects, assessment marks, and attendance records.
2. Automatically analyze student performance against configurable rules (Marks % and Attendance %).
3. Surface advisory suggestions labelled **"Needs Teacher Review"** (for learners falling below thresholds) alongside subject-level focus areas.
4. Let teachers **review** each suggestion and either **Accept it** (creating a personalized **Remedial Plan** with recommended activities and matching learning resources) or **Dismiss it** with a contextual note.
5. Track each student's progress over time (before vs. after a remedial plan) using interactive charts, printable reports, CSV exports, and REST APIs.

### Core Design Principle: Human-in-the-Loop & Non-Stigmatizing UI
LearnLift is **an assistive tool, not an automated grader**.  
- An automated flag is **only a suggestion** (`"Needs Teacher Review"`), never a permanent or punitive label.  
- The teacher always makes the final decision (accept to build a remedial plan, or dismiss with a reason such as medical leave or re-evaluation).  
- The UI avoids stigmatizing terms (like *"slow"*, *"weak student"*, or *"failed"*) on student-facing screens, using supportive terms like **"Regular Monitoring"**, **"Needs Teacher Review"**, and **"Subjects Needing Focus"**.

---

## 2. Why Is This Project Used?

| Challenge in Classrooms | How LearnLift Solves It |
|---|---|
| **Late identification:** Struggling students are often noticed only after final exams. | Evaluates continuous assessments (Quizzes, Assignments, Midterms) and attendance early. |
| **Scattered data:** Marks live in spreadsheets while attendance sits in registers. | Unifies student profiles, marks (single + bulk entry), and attendance in one SQL Server database. |
| **One-size-fits-all remediation:** Teachers lack time to tailor support per student. | `PlanRecommender` suggests targeted activities (`Revision Notes`, `Practice Questions`, `Extra Teaching Session`) and displays matching `LearningResources` for the exact focus subject. |
| **No feedback loop:** Hard to know if remedial help actually worked. | `Students/Details` plots a Chart.js **line chart over time** highlighting scores before vs. after the remedial plan start date. |
| **Academic & Syllabus Alignment:** University evaluation requires clean, explainable code. | Demonstrates every INT402 unit (C# OOP, MVC, Middleware, DI, EF Core Code First & Database First, SQL Views & Stored Procedures, Web API & Postman) synchronously without over-engineered libraries. |

---

## 3. Technologies Used and Why

| Technology / Tool | What It Does in LearnLift | Why We Chose It |
|---|---|---|
| **.NET 8 (LTS) & C# 12** | Runtime and programming language for the web app and `ConsoleDemos`. | Long-Term Support, high performance, built-in DI, crypto, and MVC support. Configured with `<RollForward>Major</RollForward>` so it also runs cleanly on .NET 10 SDKs. |
| **ASP.NET Core MVC** | Handles HTTP requests through Controllers, strongly typed ViewModels, and Razor Views. | Enforces clean separation of concerns (Model–View–Controller) and matches Unit III of the syllabus. |
| **Entity Framework Core 8 (`SqlServer`, `.Tools`, `.Design`)** | Object-Relational Mapper (ORM) for database tables, migrations, and executing SQL Views/Stored Procedures. | Supports **Code First** (`AppDbContext` + Migrations) as the main approach and **Database First** (`dotnet ef dbcontext scaffold`) for syllabus demonstration. |
| **SQL Server (LocalDB / SQL Server 2022 / Azure SQL)** | Stores all relational tables, constraints, views, and stored procedures. | Industry-standard RDBMS; supports check constraints, unique indexes, SQL Views (`vw_*`), and Stored Procedures (`sp_*`). |
| **Cookie Authentication + PBKDF2 (`Rfc2898DeriveBytes`)** | Authenticates `Admin` and `Teacher` users and enforces `[Authorize]` / `[Authorize(Roles = "Admin")]`. | Built directly into ASP.NET Core without heavy Identity/JWT/OAuth dependencies; PBKDF2 with random 16-byte salt keeps passwords secure. |
| **ASP.NET Core Session** | Stores the signed-in user's `DisplayName` and `UserRole` for the navbar. | Demonstrates server-side state management (Unit III). |
| **Bootstrap 5 & Custom CSS** | Responsive layout, cards, forms, modals/alerts, and `@media print` styles. | Clean, mobile-friendly UI with a calm teal/amber color palette and print-ready reports without needing a frontend JS framework. |
| **jQuery Validation + Unobtrusive Validation** | Client-side validation driven automatically by C# `[Required]`, `[Range]`, `[EmailAddress]` attributes. | Matches Unit III client-side validation alongside server-side `ModelState.IsValid`. |
| **Chart.js (via CDN, plain JS)** | Renders the Dashboard bar & doughnut charts and the Student Progress line chart. | Lightweight, zero-build data visualization from JSON serialized by Razor views. |
| **ASP.NET Core Web API + Postman** | Exposes `api/students` REST endpoints with DTOs and `postman/` collection/environment files. | Demonstrates attribute routing, REST status codes (`200`, `201`, `204`, `400`, `401`, `404`), and API testing (Unit VI). |
| **Docker & Docker Compose** | Multi-stage `Dockerfile` and `docker-compose.yml` (app + SQL Server 2022). | Makes local container testing and cloud deployment consistent and repeatable. |

> **Intentional Constraint:** To adhere strictly to the INT402 syllabus, the codebase is **100% synchronous** (no `async`/`await`) and excludes out-of-syllabus frameworks/libraries (no Blazor, Identity, JWT, Swagger, AutoMapper, React/Angular, etc.).

---

## 4. How LearnLift Works (End-to-End Workflow)

```mermaid
flowchart LR
    A["1. Login (Cookie Auth + Session)"] --> B["2. Enter / Import Data (Students, Marks, Attendance)"]
    B --> C["3. Analysis Engine (PerformanceAnalyzer + BaseRule)"]
    C -->|"Below Threshold"| D["Needs Teacher Review (sp_GetStudentsNeedingReview)"]
    C -->|"Above Threshold"| E["Regular Monitoring"]
    D --> F{"Teacher Review"}
    F -->|"Accept"| G["Create Remedial Plan + Matching Resources"]
    F -->|"Dismiss"| H["Record Dismissal Note"]
    G --> I["Track Progress Over Time (Chart.js + Reports + CSV)"]
```

1. **Authentication:** A user signs in at `/Account/Login`. `AccountController` verifies the PBKDF2 password hash, issues an encrypted HTTP-only authentication cookie (`Admin` or `Teacher`), and stores `DisplayName` in Session.
2. **Dashboard (`Home/Index`):** Queries SQL Server views `vw_StudentPerformance` and `vw_SubjectAverage` via EF Core `FromSqlRaw` to display KPI cards (Total Students, Needs Review, Avg Marks, Avg Attendance) and two Chart.js visualizations.
3. **Data Entry:** Teachers add/edit students (`StudentsController`), record individual or class-wide bulk marks (`AssessmentsController`), and mark attendance (`AttendanceController`). Admins can also manage subjects, learning resources, rule thresholds, users, and import marks in bulk from CSV/TXT files.
4. **Rule Evaluation:** `PerformanceAnalyzer` loads the active `RuleSetting` thresholds (default `40%` marks, `75%` attendance) and evaluates every student polymorphically using `MarksRule` and `AttendanceRule` (both inheriting from abstract `BaseRule`).
5. **Teacher Review & Planning:** On `/Analysis/NeedsReview` (backed by stored procedure `sp_GetStudentsNeedingReview`), a teacher opens `/Analysis/ReviewStudent/{id}`. `PlanRecommender` pre-selects suggested activities based on the student's scores/attendance and lists matching `LearningResources` for the focus subject. The teacher saves a `RemedialPlan` or dismisses the flag with a note.
6. **Progress & Reporting:** On `Students/Details/{id}`, stored procedure `sp_GetStudentProgress` feeds a Chart.js line chart showing performance before vs. after the remedial plan. `ReportsController` generates print-ready student/class reports and CSV downloads.

---

## 5. Detailed Explanation of Project Components

### A. Entry Point & Middleware Pipeline (`LearnLift/Program.cs` & `Middleware/`)

- **`Program.cs`:** Configures services (MVC, `AppDbContext`, DI lifetimes, Session, Cookie Auth, `ForwardedHeaders`) and builds the HTTP request pipeline. On startup, if `Database:AutoMigrate=true`, it runs `db.Database.Migrate()` and `DbSeeder.Seed(...)`.
  - **Pipeline order matters:**
    1. `UseForwardedHeaders()` — Reads `X-Forwarded-For` / `X-Forwarded-Proto` behind reverse proxies (Azure/IIS/Nginx) before redirects or auth.
    2. `ExceptionHandlingMiddleware` & `UseExceptionHandler("/Home/Error")` / `UseHsts()` — Outermost safety net catching unhandled exceptions and returning JSON `500` for `/api/*` or redirecting MVC requests to the friendly error page.
    3. `RequestLoggingMiddleware` — Wraps downstream execution with a `Stopwatch`, then writes `timestamp | method path | status | ms` to `logs/requests-YYYYMMDD.txt` using `File.AppendAllText` (falling back safely to `Path.GetTempPath()` if the host directory is read-only).
    4. `UseHttpsRedirection()` & `UseStaticFiles()` — Serves CSS/JS/Bootstrap quickly without triggering session/auth.
    5. `UseRouting()` → `UseSession()` → `UseAuthentication()` → `UseAuthorization()` — Authentication must always run before Authorization so `User.Identity` and roles are populated.

---

### B. Data Access Layer (`LearnLift/Data/` & `LearnLift/Database/`)

- **`AppDbContext.cs`:** Defines 8 entity `DbSet`s (`Students`, `Subjects`, `Assessments`, `Attendances`, `RemedialPlans`, `LearningResources`, `AppUsers`, `RuleSettings`) plus 3 keyless query types (`StudentPerformanceViewRow`, `SubjectAverageViewRow`, `StudentProgressRow`). Configures:
  - Unique indexes on `Student.RollNo`, `Subject.Code`, and `AppUser.Username`.
  - SQL check constraints: `CK_Assessment_MarksObtained` (`MarksObtained >= 0 AND MarksObtained <= MaxMarks`), `CK_Assessment_MaxMarks` (`MaxMarks > 0`), and `CK_RuleSetting_Thresholds`.
  - `DeleteBehavior.Restrict` on `RemedialPlan.Subject` to prevent SQL Server multiple-cascade-path errors.
- **`PasswordHasher.cs`:** Uses `Rfc2898DeriveBytes.Pbkdf2` (SHA-256, 100,000 iterations, 16-byte random salt) and `CryptographicOperations.FixedTimeEquals` to verify passwords without storing plaintext.
- **`DbSeeder.cs`:** Runs only when tables are empty. Seeds 2 users (`admin`, `teacher`), default `RuleSetting` (`40%` marks / `75%` attendance), 6 subjects, 12 learning resources, 30 realistic dummy students across 3 classes (`BCA Sem 5`, `BCA Sem 3`, `BSc CS Sem 5`) with 3–4 months of assessments/attendance (~23% deliberately below thresholds), and 2 sample remedial plans.
- **`Data/Migrations/`:**
  - `InitialCreate`: Creates all 8 tables, indexes, foreign keys, and check constraints.
  - `AddSqlViewsAndProcedures`: Uses `migrationBuilder.Sql(...)` to create SQL Views and Stored Procedures in SQL Server.
- **SQL Server Objects (`Database/views.sql`, `Database/procedures.sql`, `Database/DML_Demo.sql`, `Database/deploy.sql`):**
  - **`vw_StudentPerformance`:** Aggregates marks and attendance separately per student (preventing JOIN row multiplication) and computes `'Needs Teacher Review'` vs `'Regular Monitoring'` against `RuleSettings`.
  - **`vw_SubjectAverage`:** Aggregates assessment count, average marks %, and average attendance % per subject.
  - **`sp_GetStudentsNeedingReview @MarksThreshold, @AttendanceThreshold`:** Returns flagged students ordered by lowest marks and attendance.
  - **`sp_AddAssessment`:** Validates marks bounds with `THROW` and inserts an assessment row, returning the new ID.
  - **`sp_GetStudentProgress @StudentId`:** Returns chronological assessment percentages joined with subject names for the progress line chart.
  - **`deploy.sql`:** Idempotent SQL deployment script generated via `dotnet ef migrations script --idempotent`.
- **Database First Demo (`ScaffoldedModels/` & `DATABASE_FIRST.md`):** Demonstrates `dotnet ef dbcontext scaffold` on `Students` and `vw_SubjectAverage` into `ScaffoldedModels/` (`ScaffoldedDbContext.cs`, `Student.cs`, `VwSubjectAverage.cs`).

---

### C. Models, ViewModels, Custom Validation & DTOs (`LearnLift/Models/`)

- **Entities:** `Student`, `Subject`, `Assessment`, `Attendance`, `RemedialPlan`, `LearningResource`, `AppUser`, `RuleSetting`.
- **Custom Validation (`Assessment.cs`):** `MarksNotExceedMaxAttribute` (inherits `ValidationAttribute`) ensures `MarksObtained <= MaxMarks` on server-side validation.
- **Form & List ViewModels (`ViewModels.cs`, `AnalysisViewModels.cs`, `DashboardAndReportViewModels.cs`, `LoginViewModel.cs`):** Keep form binding separate from raw EF entities (prevents overposting attacks).
- **Web API DTOs (`ApiDtos.cs`):** `StudentDto`, `StudentCreateUpdateDto`, `StudentAnalysisDto`, `ApiLoginDto` ensure clean JSON contracts without circular navigation properties or leaking internal DB fields.

---

### D. Business Logic Services & Dependency Injection (`LearnLift/Services/`)

| Service / Interface | DI Lifetime (`Program.cs`) | Purpose & Syllabus Concepts |
|---|---|---|
| `BaseRule`, `MarksRule`, `AttendanceRule` (`Rules.cs`) | Instantiated per evaluation | **OOP:** Abstract base class with private fields (encapsulation), constructor, abstract `Evaluate(StudentMetrics)` overridden in derived classes (inheritance & polymorphism), plus `try/catch/finally`. |
| `IPerformanceAnalyzer` / `PerformanceAnalyzer` | **Scoped** (uses `AppDbContext`) | Computes marks % and attendance % safely (`try/catch/finally`), runs polymorphic rules, builds subject breakdowns, calls `sp_GetStudentsNeedingReview`, formats names with string methods, and ranks students via a hand-written **Bubble Sort** on arrays (`GetRankedStudents`). |
| `IPlanRecommender` / `PlanRecommender` | **Transient** (stateless logic) | Suggests activities (`<30%` → Extra Teaching Session + Revision Notes; `30%–threshold` → Practice Questions; low attendance → Extra Teaching Session) and formats summary strings. |
| `IReportService` / `ReportService` | **Scoped** (uses `AppDbContext`) | Queries `vw_StudentPerformance` for class reports, builds CSV downloads using `MemoryStream`/`StreamWriter`/`StringBuilder`, and parses uploaded `.csv`/`.txt` files line-by-line (`StreamReader`), validating each row and writing an audit log file. |

---

### E. MVC Controllers & Views (`LearnLift/Controllers/` & `LearnLift/Views/`)

| Controller | Access Role | Responsibilities |
|---|---|---|
| `AccountController` | Anonymous / Authenticated | Cookie sign-in (`Login`), Session storage (`DisplayName`, `UserRole`), `Logout`, `AccessDenied`. |
| `HomeController` | `[Authorize]` (`About` & `Error` public) | Dashboard (`Index`) powered by SQL Views + Chart.js; `About` ("How It Works"); `Error`. |
| `StudentsController` | `[Authorize]` | Student CRUD, QueryString search & class filter, hand-written pagination, `Details` profile with `sp_GetStudentProgress` line chart. |
| `SubjectsController` | `[Authorize(Roles = "Admin")]` | Admin CRUD for course subjects. |
| `AssessmentsController` | `[Authorize]` | Assessment marks list, single entry, and `BulkEntry` (enter marks for an entire class in one table). |
| `AttendanceController` | `[Authorize]` | Attendance summaries per student & per subject, plus `Mark` (class-wide Present/Absent checklist). |
| `AnalysisController` | `[Authorize]` | `NeedsReview`, `RankedList` (Bubble Sort), and `ReviewStudent` (`AcceptFlag` to create a remedial plan or `DismissFlag` with note). |
| `PlansController` | `[Authorize]` | View/filter/create/edit/delete `RemedialPlans` and display matching `LearningResources`. |
| `ResourcesController` | `[Authorize(Roles = "Admin")]` | Admin CRUD for `LearningResources` (Notes, Practice, Video Link). |
| `ReportsController` | `[Authorize]` (`ImportMarks` Admin only) | Printable `StudentReport` & `ClassReport`, `ExportClassCsv`, `ImportMarks` file upload, `DownloadSampleCsv`. |
| `AdminController` | `[Authorize(Roles = "Admin")]` | Configure `RuleSettings` thresholds (`MarksThreshold`, `AttendanceThreshold`) and manage/toggle `AppUsers`. |
| `HealthController` | `[AllowAnonymous]` | `GET /health` checks `AppDbContext.Database.CanConnect()` and returns `200 Healthy` or `503 Unhealthy`. |

- **Shared Layout & Partials (`Views/Shared/`):**
  - `_Layout.cshtml`: Responsive Bootstrap 5 navbar showing Session `DisplayName`, role-conditional Admin menu, `@RenderSection("Scripts", required: false)`.
  - `_FlashMessages.cshtml`: Displays `TempData["SuccessMessage"]`, `TempData["ErrorMessage"]`, `TempData["InfoMessage"]`.
  - `_Pagination.cshtml` & `_StudentSummaryCard.cshtml`: Reusable UI components.

---

### F. REST Web API & Postman (`Controllers/Api/` & `postman/`)

- **Attribute Routing vs. Convention Routing:** MVC controllers use convention routing (`{controller=Home}/{action=Index}/{id?}` in `Program.cs`), while API controllers use attribute routing (`[Route("api/students")]`, `[Route("api/auth")]`).
- **`StudentsApiController`:**
  - `GET /api/students` → `200 OK` (`List<StudentDto>`)
  - `GET /api/students/{id}` → `200 OK` or `404 NotFound`
  - `GET /api/students/{id}/analysis` → `200 OK` (`StudentAnalysisDto`) or `404 NotFound`
  - `POST /api/students` (`[Authorize]`) → `201 Created` or `400 BadRequest`
  - `PUT /api/students/{id}` (`[Authorize]`) → `204 NoContent`, `400`, or `404`
  - `DELETE /api/students/{id}` (`[Authorize]`) → `204 NoContent` or `404`
- **`AuthApiController`:** `POST /api/auth/login` and `POST /api/auth/logout` let Postman authenticate with Cookie Authentication (`Program.cs` returns `401` JSON instead of HTML `302` redirect for unauthenticated `/api/*` calls).
- **Postman Files:** `postman/LearnLift.postman_collection.json` and `postman/LearnLift.postman_environment.json` (using `{{baseUrl}}` and capturing `createdStudentId`).

---

### G. Separate C# Practicals Project (`LearnLift/ConsoleDemos/`)

A standalone menu-driven console app (`ConsoleDemos/Program.cs`) demonstrating all 13 Unit I–II practicals:
1. Arithmetic operations · 2. Swap two variables · 3. Odd/Even · 4. Largest of 3 numbers (`?:` ternary operator) · 5. Leap year · 6. Student total marks/percentage/division (`StudentMarksRecord`) · 7. String concatenation & methods · 8. User-defined `InvalidMarksException` with `try/catch/finally` · 9. Simple calculator · 10. Personalized greeting · 11. Bubble Sort & Quick Sort on `int[]` · 12. Favourite subject class (`ModernWebProgramming`) · 13. File read, uppercase transform, and write to another file.

---

### H. Deployment & Configuration Files

- **`appsettings.json` & `appsettings.Production.json`:** Default LocalDB connection for development; `AutoMigrate=false` in production; environment-variable overrides (`ConnectionStrings__DefaultConnection`, `SeedAdmin__Password`, `SeedTeacher__Password`).
- **`.env.example` & `.gitignore`:** Keeps secrets, `bin/`, `obj/`, and `logs/` out of source control.
- **`Dockerfile`, `.dockerignore`, `docker-compose.yml`:** Multi-stage .NET 8 build + SQL Server 2022 container setup.
- **`DEPLOYMENT.md`:** Step-by-step instructions for Azure App Service + Azure SQL, MonsterASP.NET/Somee, and Docker.

---

## 6. Quick Viva Questions & Answers

1. **Why is `PerformanceAnalyzer` registered as `Scoped` while `PlanRecommender` is `Transient`?**  
   `PerformanceAnalyzer` depends on `AppDbContext`, which EF Core registers as `Scoped` (one instance per HTTP request). A `Scoped` service cannot safely be injected into a `Singleton`, and `Scoped` reuses the same DbContext within a request. `PlanRecommender` holds no state and no DB dependency, so `Transient` is ideal.
2. **Where are Abstraction, Inheritance, and Polymorphism shown?**  
   In `Services/Rules.cs`: `BaseRule` is an `abstract` class with encapsulated private fields (`_ruleName`, `_threshold`) and an abstract `Evaluate(StudentMetrics)` method. `MarksRule` and `AttendanceRule` inherit from `BaseRule` and override `Evaluate(...)`, and `PerformanceAnalyzer` loops over a `BaseRule[]` array calling `rule.Evaluate(metrics)` polymorphically.
3. **Why does middleware order in `Program.cs` matter?**  
   `ExceptionHandlingMiddleware` must be near the top to catch exceptions from downstream components; `RequestLoggingMiddleware` wraps routing/controllers to record the final status code and total duration; `UseRouting()` must precede `UseAuthentication()`, which must precede `UseAuthorization()` before endpoints execute.
4. **How do you prevent SQL injection when calling Stored Procedures and Views?**  
   Parameter values are passed using EF Core `FromSqlInterpolated($"EXEC dbo.sp_GetStudentsNeedingReview @MarksThreshold={marksThreshold}, @AttendanceThreshold={attendanceThreshold}")`, which automatically turns interpolated values into parameterized SQL parameters rather than raw string concatenation.
5. **What is the difference between Convention Routing and Attribute Routing in this project?**  
   MVC controllers (`Home`, `Students`, `Analysis`, etc.) use convention routing defined once in `Program.cs` (`{controller=Home}/{action=Index}/{id?}`), while Web API controllers (`StudentsApiController`, `AuthApiController`) use attribute routing (`[Route("api/students")]`, `[HttpGet("{id}/analysis")]`).
