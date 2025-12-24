# Attendance Tracker - Ultra-Simple Student Management System

## 🎯 Project Overview
**AttendanceTracker** is an ultra-simple, production-ready ASP.NET Core 9 application for managing student attendance. Built with Razor Pages, SQLite, and Tailwind CSS + DaisyUI.

### Tech Stack
- **Framework:** ASP.NET Core 9 (Razor Pages)
- **Database:** SQLite (single `attendance.db` file)
- **Authentication:** Cookie-based (manual, no Identity framework)
- **Styling:** Tailwind CSS + DaisyUI (CDN)
- **Architecture:** Single project, role-based access control

---

## 📁 Project Structure
```
AttendanceTracker/
├── Pages/
│   ├── Login.cshtml & Login.cshtml.cs          # Authentication
│   ├── Logout.cshtml & Logout.cshtml.cs        # Sign out
│   ├── Shared/
│   │   ├── _Layout.cshtml                      # Master layout
│   │   ├── _ViewImports.cshtml
│   │   └── _ViewStart.cshtml
│   ├── Admin/
│   │   ├── Students.cshtml & .cs               # Manage students
│   │   └── Courses.cshtml & .cs                # Manage courses
│   ├── Teacher/
│   │   ├── MyCourses.cshtml & .cs              # View assigned courses
│   │   ├── MarkAttendance.cshtml & .cs         # Record attendance
│   │   └── AttendanceHistory.cshtml & .cs      # View past records
│   └── Student/
│       └── MyAttendance.cshtml & .cs           # View personal attendance
├── Models/
│   └── Models.cs                               # 5 EF Core entities
├── Data/
│   └── AttendanceDbContext.cs                  # DbContext
├── wwwroot/                                    # Static files (empty, using CDN)
├── Program.cs                                  # App config & seed data
├── appsettings.json                            # Connection string
├── AttendanceTracker.csproj                    # Project file
└── Dockerfile                                  # Optional Docker support
```

---

## 🚀 Quick Start (60 seconds)

### Prerequisites
- .NET 9 SDK installed
- Windows/Mac/Linux

### Run Locally
```bash
cd AttendanceTracker
dotnet restore
dotnet run
```

Open browser: **http://localhost:5000**

### Default Credentials
| Role | Email | Password |
|------|-------|----------|
| Admin | admin@school.com | password123 |
| Teacher | teacher@school.com | password123 |
| Student | student@school.com | password123 |

---

## 🐳 Docker (Optional)

### Build & Run
```bash
docker build -t attendance-tracker .
docker run -p 5000:5000 -v attendance-db:/app attendance-tracker
```

The database persists in the Docker volume.

---

## 📊 Core Features

### 1. **Login** (Role-based)
- Simple email + password authentication
- Select role at login time
- Cookie-based session (7-day expiration)

### 2. **Admin Dashboard**
- **Students:** List, Add, Edit, Delete
- **Courses:** List, Add, Edit, Delete (assign teacher)

### 3. **Teacher Portal**
- **My Courses:** View assigned courses (card layout)
- **Mark Attendance:** Select date → mark P/A/L/E for all students
- **Attendance History:** View summary by date

### 4. **Student Dashboard**
- **My Attendance:** Colored table by course with stats (P/A/L/E counts)

---

## 🗄️ Database Schema (Minimal)

### Tables (5 entities)
```sql
AppUser (Id, Email, PasswordHash, Role)
Student (Id, Name, RollNumber, Email)
Teacher (Id, Name, Email)
Course (Id, Name, Code, TeacherId)
Attendance (Id, StudentId, CourseId, Date, Status)
```

**Auto-created on first run.** Seed data included: 1 admin, 1 teacher, 3 students, 2 courses.

---

## 🔐 Security Notes
- ⚠️ **Passwords are stored in plain text** (for simplicity). In production, use `BCrypt.Net-Next`.
- ⚠️ **No CSRF protection on forms** (add `@Html.AntiForgeryToken()` if needed).
- ✅ **Role-based authorization** on all protected pages (`[Authorize]` attribute).
- ✅ **HTTPS redirect** disabled for localhost development.

---

## 🎨 UI Stack

### Styling Framework
- **Tailwind CSS** (via CDN: `https://cdn.tailwindcss.com`)
- **DaisyUI 4** (component library: `https://cdn.jsdelivr.net/npm/daisyui@4.11.1/dist/full.min.css`)

### Example Components Used
- `navbar`, `card`, `table`, `button`, `form-control`, `modal`, `alert`, `badge`, `stats`

---

## 🔧 Extending the App

### Add a New Page
1. Create `Pages/YourFolder/YourPage.cshtml`
2. Create `Pages/YourFolder/YourPage.cshtml.cs` (with `PageModel`)
3. Add `[Authorize]` attribute to restrict access
4. Inject `AttendanceDbContext` via constructor

### Add a New Model
1. Create class in `Models/Models.cs`
2. Add `DbSet<YourModel>` to `AttendanceDbContext`
3. Run: `dotnet ef migrations add YourMigration`
4. Run: `dotnet ef database update`

### Change Authentication
- Simple: Update passwords in `Program.cs` seed section
- Advanced: Replace with `Microsoft.AspNetCore.Identity` (more complex)

---

## 📦 Dependencies
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="9.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="9.0.0" />
```

No other NuGet packages required.

---

## 🛠️ Development Workflow

### Add Entity & Database Table
```bash
# 1. Add class to Models/Models.cs
# 2. Add DbSet to AttendanceDbContext
# 3. If using migrations:
dotnet ef migrations add AddMyTable
dotnet ef database update
```

### Run Locally
```bash
dotnet run
```

### View Database
- SQLite file: `attendance.db` (in project root)
- Open with: SQLite Studio, DBeaver, or VS Code extension

---

## 🚨 Common Issues

**Q: Port 5000 already in use?**
```bash
dotnet run --urls "http://localhost:5001"
```

**Q: Database locked?**
- Close the app and delete `attendance.db`, it will recreate on next run.

**Q: Can't login?**
- Check `appsettings.json` → `DefaultConnection` string
- Verify seed data ran (check database file exists)

---

## ✅ Testing Users

Pre-seeded accounts (edit in `Program.cs`):

```csharp
new AppUser { Email = "admin@school.com", PasswordHash = "password123", Role = "Admin" },
new AppUser { Email = "teacher@school.com", PasswordHash = "password123", Role = "Teacher" },
new AppUser { Email = "student@school.com", PasswordHash = "password123", Role = "Student" }
```

---

## 📝 License
MIT - Free to use and modify.

---

## 🎓 Learning Resources
- [ASP.NET Core Razor Pages](https://docs.microsoft.com/en-us/aspnet/core/razor-pages/)
- [EF Core SQLite](https://docs.microsoft.com/en-us/ef/core/providers/sqlite/)
- [Tailwind CSS](https://tailwindcss.com)
- [DaisyUI Components](https://daisyui.com/components/)

---

**Built with ❤️ for simplicity and productivity.**
