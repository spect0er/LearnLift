# Database First Demonstration (Unit IV)

This project uses **Code First** (`AppDbContext` and EF Core Migrations in `Data/Migrations/`) as its primary database workflow.  
To demonstrate the **Database First** approach from Unit IV of the INT402 syllabus, we also scaffolded one table (`Students`) and one SQL Server view (`vw_SubjectAverage`) from the live SQL Server database into a separate `ScaffoldedModels/` folder.

> Note: `ScaffoldedModels/` is **not** used by the main application controllers or services; it is included for syllabus demonstration and compiles cleanly inside the project.

## Exact Scaffold Command Used

Make sure the database has already been created and migrated (either by running the app once or running `dotnet ef database update`), then run:

```bash
dotnet ef dbcontext scaffold "Server=(localdb)\mssqllocaldb;Database=LearnLiftDb;Trusted_Connection=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer --project LearnLift/LearnLift.csproj --table Students --table vw_SubjectAverage --output-dir ScaffoldedModels --context-dir ScaffoldedModels --context ScaffoldedDbContext --no-onconfiguring --force
```

## Generated Files

- `ScaffoldedModels/ScaffoldedDbContext.cs` — Generated `DbContext` mapping `Students` and the keyless view `vw_SubjectAverage`.
- `ScaffoldedModels/Student.cs` — Generated entity class for the `Students` table.
- `ScaffoldedModels/VwSubjectAverage.cs` — Generated entity class for the `vw_SubjectAverage` SQL Server view.

## Code First vs. Database First (Viva Quick Comparison)

| Aspect | Code First (Primary in this project) | Database First (Demonstrated here) |
|---|---|---|
| Starting point | C# entity classes + `AppDbContext` | Existing SQL Server database schema |
| Command | `dotnet ef migrations add` / `database update` | `dotnet ef dbcontext scaffold` |
| Files produced | Migrations + `AppDbContextModelSnapshot.cs` | `ScaffoldedDbContext.cs` + entity classes |
| Best suited for | New greenfield applications | Legacy or DBA-managed databases |
