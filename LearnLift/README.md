# LearnLift — Personalized Remedial Learning Support System

Course Project for **INT402: Modern Web Programming Tools and Techniques** (*Slow Learner Identification and Personalized Remedial Learning System*)  
Tech Stack: **.NET 8 (LTS)**, **C# 12**, **ASP.NET Core MVC**, **Entity Framework Core 8**, **SQL Server**, **Bootstrap 5**, **Chart.js**

---

## Project Philosophy (Human-in-the-Loop)

This application assists teachers by analyzing student marks and attendance against configurable thresholds and surfacing advisory suggestions labelled **"Needs Teacher Review"** (never permanent or stigmatizing labels). Teachers review the breakdown and choose to **Accept & Create a Remedial Plan** (with personalized activities and linked learning resources) or **Dismiss with a Note**.

---

## Key Features

- **Cookie Authentication & Role-Based Authorization (`Admin`, `Teacher`):** PBKDF2 (`Rfc2898DeriveBytes`) salted password hashing, Session-backed display name in the navbar.
- **Student Management (MVC CRUD):** Search by name/roll number and filter by class via QueryString, hand-written pagination, server & client-side validation, `TempData` flash alerts.
- **Subjects, Assessments & Bulk Marks Entry:** Admin subject CRUD, custom validation attribute (`MarksObtained <= MaxMarks`), single entry and full-class bulk marks entry.
- **Attendance Tracking:** Mark class attendance per subject/date and view attendance % per student and per subject.
- **OOP Analysis Engine (`PerformanceAnalyzer`):** Abstract `BaseRule` with polymorphic `MarksRule` & `AttendanceRule`, `try/catch/finally`, Bubble Sort ranked list, string formatting, and `sp_GetStudentsNeedingReview`.
- **Remedial Plans & Learning Resources:** System-suggested activities (`Revision Notes`, `Practice Questions`, `Extra Teaching Session`), matching subject resources, and status tracking (`Planned`, `In Progress`, `Completed`, `Dismissed`).
- **Dashboard & Progress Charts (Chart.js):** SQL View-powered KPI cards, Subject Average bar chart, Monitoring Distribution doughnut chart, and per-student marks trend line chart (before vs. after remedial plan).
- **Reports & File I/O:** Printable student and class reports, CSV export (`StreamWriter`), and Admin CSV/TXT marks importer with line-by-line validation and log file output.
- **Custom Middleware & Health Check:** Daily request file logger (`logs/requests-YYYYMMDD.txt`), friendly exception middleware, and `GET /health`.
- **REST Web API & Postman Collection:** `api/students` attribute-routed CRUD + `/analysis` DTO endpoints with Postman collection & environment.
- **ConsoleDemos Practicals App:** Separate menu-driven console application covering all 13 Unit I–II C# practicals.

---

## Prerequisites & Local Setup

- [.NET 8 SDK](https://dotnet.microsoft.com/download) (also runs on .NET 10 SDK with `RollForward=Major` configured in `.csproj`)
- **SQL Server LocalDB** (included with Visual Studio / SQL Server Express) or SQL Server 2022

### Exact Commands to Run Locally

From the root folder (`Project/`):

```bash
# 1. Restore and build the entire solution
dotnet build

# 2. (Optional) Apply migrations manually — also runs automatically on startup when Database:AutoMigrate=true
dotnet ef database update --project LearnLift/LearnLift.csproj --context AppDbContext

# 3. Run the web application
dotnet run --project LearnLift/LearnLift.csproj
```

Open the URL shown in the terminal (for example `http://localhost:5xxx` or `https://localhost:7xxx`).

To run the separate **ConsoleDemos** C# practicals app:
```bash
dotnet run --project LearnLift/ConsoleDemos/ConsoleDemos.csproj
```

---

## Demo Login Credentials

Seeded automatically on first startup when `AppUsers` is empty (passwords can be overridden via `SeedAdmin__Password` and `SeedTeacher__Password` environment variables):

| Role | Username | Password | Capabilities |
|---|---|---|---|
| **Admin** | `admin` | `Admin@123` | Full access + Subjects, Learning Resources, Marks File Import, Rule Thresholds, User Management |
| **Teacher** | `teacher` | `Teacher@123` | Students, Marks, Bulk Entry, Attendance, Analysis & Needs Review, Remedial Plans, Reports |

---

## How to Test the Web API with Postman

1. Start the web app (`dotnet run --project LearnLift/LearnLift.csproj`). Note the HTTP port (e.g., `http://localhost:5099` or from `Properties/launchSettings.json`).
2. Open **Postman** → click **Import** and import both files from `LearnLift/postman/`:
   - `LearnLift.postman_collection.json`
   - `LearnLift.postman_environment.json`
3. Select the **LearnLift Local** environment in the top-right dropdown and set `baseUrl` to your running app URL (e.g. `http://localhost:5099`).
4. Run requests in order:
   - **1. Health Check** (`GET {{baseUrl}}/health`) → verifies `200 OK` and database connection.
   - **2. Login (Cookie Auth)** (`POST {{baseUrl}}/api/auth/login`) → Postman automatically stores the authentication cookie for write endpoints.
   - **3. Get All Students** (`GET {{baseUrl}}/api/students`) → returns `200 OK` with `StudentDto[]`.
   - **4. Get Student By ID** (`GET {{baseUrl}}/api/students/1`) → returns `200 OK` (or `404` for nonexistent ID).
   - **5. Get Student Analysis** (`GET {{baseUrl}}/api/students/2/analysis`) → returns `200 OK` with rules breakdown.
   - **6. Create Student** (`POST {{baseUrl}}/api/students`) → returns `201 Created` and saves `createdStudentId` in the environment.
   - **7. Update Student** (`PUT {{baseUrl}}/api/students/{{createdStudentId}}`) → returns `204 No Content`.
   - **8. Delete Student** (`DELETE {{baseUrl}}/api/students/{{createdStudentId}}`) → returns `204 No Content`.
   - **9. Logout** (`POST {{baseUrl}}/api/auth/logout`) → signs out the cookie session.

---

## Assumptions & Simple Design Choices

- **Dismissed Flags Stored in `RemedialPlans` (`Status = "Dismissed"`):** Keeps the database strictly to the 8 specified entities while recording dismissal notes, reviewer name, and date.
- **API Cookie Login Helper (`POST /api/auth/login`):** Added alongside the MVC anti-forgery login page so Postman can authenticate cleanly using standard Cookie Authentication without introducing disallowed JWT/OAuth packages.
- **No `async/await`:** All controllers, services, middleware invocations, and data access calls are written synchronously to stay strictly within the INT402 syllabus.

---

## Additional Documentation

- [PROJECT_NOTES.md](PROJECT_NOTES.md) — Complete project notes, architecture, tech rationale, component guide, and viva Q&A
- [SYLLABUS_MAPPING.md](SYLLABUS_MAPPING.md) — Complete Unit-by-Unit mapping to source files
- [DATABASE_FIRST.md](DATABASE_FIRST.md) — Database First `dotnet ef dbcontext scaffold` demonstration
- [DEPLOYMENT.md](DEPLOYMENT.md) — Azure App Service, MonsterASP.NET/Somee, and Docker deployment steps
