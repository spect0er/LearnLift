# Syllabus Mapping — INT402: Modern Web Programming Tools and Techniques

Every feature in this project maps strictly to the allowed syllabus topics.

| Syllabus Unit | Topic | File(s) Demonstrating It |
|---|---|---|
| **Unit I** | .NET Core / ASP.NET Core, .NET CLI, VS Code, C# Basics | `LearnLift.slnx`, `LearnLift/LearnLift.csproj`, `LearnLift/Program.cs`, `LearnLift/ConsoleDemos/Program.cs` |
| **Unit II** | Variables, data types, operators, `if/else`, conditional (`?:`) operator | `LearnLift/ConsoleDemos/Program.cs`, `LearnLift/Services/PlanRecommender.cs`, `LearnLift/Services/PerformanceAnalyzer.cs` |
| **Unit II** | Loops (`for`, `foreach`, `while`), `break` / `continue` / `return` | `LearnLift/Controllers/StudentsController.cs` (pagination), `LearnLift/Services/ReportService.cs` (line-by-line file import), `LearnLift/ConsoleDemos/Program.cs` |
| **Unit II** | Arrays & sorting an integer/double array (Bubble Sort, Quick Sort) | `LearnLift/Services/PerformanceAnalyzer.cs` (`GetRankedStudents`), `LearnLift/ConsoleDemos/Program.cs` |
| **Unit II** | Strings and string methods (`Trim`, `Split`, `ToUpper`, `Substring`, `Join`) | `LearnLift/Services/PerformanceAnalyzer.cs` (`FormatDisplayName`), `LearnLift/Services/PlanRecommender.cs`, `LearnLift/ConsoleDemos/Program.cs` |
| **Unit II** | OOP (classes, objects, encapsulation, abstraction, constructors, inheritance, polymorphism, abstract classes) | `LearnLift/Services/Rules.cs` (`BaseRule`, `MarksRule`, `AttendanceRule`), `LearnLift/ConsoleDemos/Program.cs` (`ModernWebProgramming`, `StudentMarksRecord`) |
| **Unit II** | Exception handling (`try/catch/finally` & user-defined exception) | `LearnLift/Services/Rules.cs`, `LearnLift/Services/PerformanceAnalyzer.cs`, `LearnLift/ConsoleDemos/Program.cs` (`InvalidMarksException`) |
| **Unit III** | ASP.NET Core MVC folder structure & MVC pattern | `LearnLift/Controllers/`, `LearnLift/Models/`, `LearnLift/Views/` |
| **Unit III** | Controllers & Request handling | `StudentsController.cs`, `SubjectsController.cs`, `AssessmentsController.cs`, `AttendanceController.cs`, `AnalysisController.cs`, `PlansController.cs`, `ResourcesController.cs`, `ReportsController.cs`, `AdminController.cs`, `HomeController.cs` |
| **Unit III** | Razor syntax, `_Layout`, Sections, `_ViewStart`, `_ViewImports`, Partials | `Views/Shared/_Layout.cshtml`, `Views/_ViewStart.cshtml`, `Views/_ViewImports.cshtml`, `Views/Shared/_FlashMessages.cshtml`, `Views/Shared/_Pagination.cshtml`, `Views/Shared/_StudentSummaryCard.cshtml` |
| **Unit III** | `ViewBag`, `ViewData`, `TempData` | `Controllers/HomeController.cs`, `Controllers/StudentsController.cs`, `Views/Home/Index.cshtml`, `Views/Shared/_FlashMessages.cshtml` |
| **Unit III** | Session & state management | `Program.cs` (`AddSession`, `UseSession`), `Controllers/AccountController.cs` (`HttpContext.Session.SetString`), `Views/Shared/_Layout.cshtml` (`Context.Session.GetString`) |
| **Unit III** | QueryString, forms, model binding | `Controllers/StudentsController.cs` (`Index(search, classFilter, page)`), `Views/Students/Index.cshtml`, `Views/Assessments/BulkEntry.cshtml`, `Views/Attendance/Mark.cshtml` |
| **Unit III** | Server-side & client-side validation (Data Annotations + Custom Attribute + jQuery Unobtrusive Validation) | `Models/Student.cs`, `Models/Assessment.cs` (`MarksNotExceedMaxAttribute`), `Views/Shared/_ValidationScriptsPartial.cshtml`, `Views/Students/Create.cshtml` |
| **Unit IV** | Middleware pipeline, built-in middleware, **custom middleware** | `Program.cs`, `Middleware/RequestLoggingMiddleware.cs`, `Middleware/ExceptionHandlingMiddleware.cs` |
| **Unit IV** | Dependency Injection (Scoped & Transient lifetimes) | `Program.cs`, `Services/IPerformanceAnalyzer.cs`, `Services/IReportService.cs`, `Controllers/AnalysisController.cs`, `Controllers/ReportsController.cs` |
| **Unit IV** | **Code First** approach (EF Core + Migrations) | `Data/AppDbContext.cs`, `Data/Migrations/`, `Data/DbSeeder.cs` |
| **Unit IV** | **Database First** approach (`dbcontext scaffold`) | `DATABASE_FIRST.md`, `ScaffoldedModels/ScaffoldedDbContext.cs`, `ScaffoldedModels/Student.cs`, `ScaffoldedModels/VwSubjectAverage.cs` |
| **Unit IV** | Authentication (Cookie + PBKDF2 hashing) & Authorization (`[Authorize]`, Roles) | `Program.cs`, `Data/PasswordHasher.cs`, `Controllers/AccountController.cs`, `Controllers/AdminController.cs`, `Controllers/SubjectsController.cs` |
| **Unit V** | SQL Server tables, DML, constraints, clauses, operators, joins | `Data/AppDbContext.cs`, `Database/DML_Demo.sql` |
| **Unit V** | SQL Server **Views** (`vw_StudentPerformance`, `vw_SubjectAverage`) | `Database/views.sql`, `Data/Migrations/20261203075349_AddSqlViewsAndProcedures.cs`, `Controllers/HomeController.cs`, `Services/ReportService.cs` |
| **Unit V** | SQL Server **Stored Procedures** (`sp_GetStudentsNeedingReview`, `sp_AddAssessment`, `sp_GetStudentProgress`) | `Database/procedures.sql`, `Data/Migrations/20261203075349_AddSqlViewsAndProcedures.cs`, `Services/PerformanceAnalyzer.cs`, `Controllers/StudentsController.cs` |
| **Unit VI** | REST, ASP.NET Core Web API, CRUD, DTOs, Attribute vs Convention Routing | `Controllers/Api/StudentsApiController.cs`, `Controllers/Api/AuthApiController.cs`, `Models/ApiDtos.cs`, `Program.cs` |
| **Unit VI** | **Postman testing** | `postman/LearnLift.postman_collection.json`, `postman/LearnLift.postman_environment.json`, `README.md` |
| **Practicals** | File read/write, Bubble Sort / Quick Sort, Console app, EF Core CRUD, DI, Basic/Cookie Auth, Session | `Services/ReportService.cs` (`ImportMarksFromStream`, `GenerateClassCsv`), `Middleware/RequestLoggingMiddleware.cs`, `ConsoleDemos/Program.cs` |
| **Allowed UI** | HTML, CSS, Bootstrap 5, Chart.js (CDN, plain JS) | `Views/Shared/_Layout.cshtml`, `wwwroot/css/site.css`, `Views/Home/Index.cshtml`, `Views/Students/Details.cshtml` |
