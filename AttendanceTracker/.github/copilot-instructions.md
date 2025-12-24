# Copilot Instructions — AttendanceTracker (simple Razor Pages app)

This file tells an AI coding assistant how the project is organized and what patterns to follow when editing or adding code.

- Purpose: single-project ASP.NET Core 9 Razor Pages app for marking and viewing attendance. Keep changes minimal, explicit and easy to understand.

Key facts (quick):
- Single project: `AttendanceTracker` (Razor Pages). No separate API or client.
- DB: SQLite file `attendance.db` (created/seeded in `Program.cs`). EF Core DbContext: `Data/AttendanceDbContext.cs`.
- Auth: Cookie authentication configured in `Program.cs`. Users are simple `AppUser` records in `Models/Models.cs` (plain passwords for demo).
- UI: Tailwind + DaisyUI via CDN in `Pages/Shared/_Layout.cshtml` (no build tooling).
- Pages are organized by role under `Pages/Admin`, `Pages/Teacher`, `Pages/Student`.

Where to look first (big-picture):
- `Program.cs` — app boot, DI, cookie auth, DB EnsureCreated + seed data, and default URL.
- `Data/AttendanceDbContext.cs` — DbSets: `Users`, `Students`, `Teachers`, `Courses`, `Attendances`.
- `Models/Models.cs` — EF models (AppUser, Student, Teacher, Course, Attendance).
- `Pages/Login.cshtml(.cs)` — simple login and role selection; sets claim keys `email` and `role`.
- `Pages/Shared/_Layout.cshtml` — global layout and nav; references user claims for display.

Coding patterns & conventions (project-specific):
- Razor Pages only. A page folder maps to the `AttendanceTracker.Pages.<Folder>` namespace. Page model classes are in the matching namespace (file-scoped `namespace AttendanceTracker.Pages.<Folder>;`).
- Simple role guard: pages use `[Authorize]` and then check `User.FindFirst("role")?.Value` and throw `UnauthorizedAccessException()` (simple redirect is done in Login).
- Manual model lookup: code uses the `AttendanceDbContext` directly in PageModel constructors (no service layer, keep logic minimal).
- Names: prefer fully-qualified model types if name conflicts appear (e.g., `AttendanceTracker.Models.Student`) — there are folder namespaces like `Pages.Student` which can conflict with model names.
- Persistence: no migrations required for demo — DB is created (`EnsureCreated`) and seeded in `Program.cs`.

Critical developer workflows (explicit commands):
- Restore & run locally:
  - `dotnet restore`
  - `dotnet run`  (opens on `http://localhost:5000` per `Program.cs`)
- Rebuild: `dotnet build`
- Inspect DB: open `attendance.db` with SQLite browser (it lives in project root after first run).

Files you will change most often:
- `Pages/Admin/Students.cshtml.cs` and `Pages/Admin/Courses.cshtml.cs` — CRUD logic (keep it simple: find, modify properties, SaveChanges)
- `Pages/Teacher/MarkAttendance.cshtml.cs` — create `Attendance` rows for a date
- `Pages/Student/MyAttendance.cshtml.cs` — read-only views grouped by course

How to add a new page (do this exactly):
1. Add Razor page file `Pages/<RoleOrArea>/MyPage.cshtml` and code-behind `MyPage.cshtml.cs`.
2. Put code-behind namespace as `namespace AttendanceTracker.Pages.<RoleOrArea>;` (file-scoped namespace). Make class `public class MyPageModel : PageModel`.
3. Inject `AttendanceDbContext` via constructor and keep logic simple. Use `[Authorize]` where needed.
4. Use existing UI components (cards, tables, alerts) from `Pages/Shared/_Layout.cshtml` and DaisyUI.

Example snippets (copy/paste safe):
- Check role in OnGet/OnPost:
  - `if (User.FindFirst("role")?.Value != "Teacher") throw new UnauthorizedAccessException();`
- Querying model:
  - `var teacher = _db.Teachers.FirstOrDefault(t => t.Email == User.FindFirst("email")?.Value);`
- Add attendance quick pattern:
  - `db.Attendances.Add(new Attendance{ StudentId = s.Id, CourseId = courseId, Date = date, Status = "P" }); db.SaveChanges();`

Testing notes and gotchas:
- Password storage is plain-text in seed (demo only). When editing authentication code, replace with hashing immediately.
- Watch for name collisions: folder `Pages/Student` vs model `Student` — if the compiler resolves to a namespace, fully-qualify the model type.
- Seed runs only when `db.Users.Any()` is false. To re-seed, remove `attendance.db` and restart.

Goal for AI edits:
- Keep changes minimal and explicit. Prefer clarity over clever refactors.
- When adding dependencies, update `AttendanceTracker.csproj` and explain why.
- If a proposed change modifies auth, DB shape, or seeding, include a short migration/rollback plan.

If something is ambiguous, ask 1 targeted question (e.g., "Should passwords be hashed now?").

-----

If you want, I can also add a short CONTRIBUTING.md or inline code comments for future maintainers.
