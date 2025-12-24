using System;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AttendanceTracker.Data;

namespace AttendanceTracker.Pages.Admin;

[Authorize]
public class IndexModel : PageModel
{
    private readonly AttendanceDbContext _db;

    public int CoursesCount { get; set; }
    public int StudentsCount { get; set; }
    public int ActiveStudentsCount { get; set; }
    public int TeachersCount { get; set; }

    public IndexModel(AttendanceDbContext db) => _db = db;

    public void OnGet()
    {
        if (User.FindFirst("role")?.Value != "Admin")
            throw new UnauthorizedAccessException();

        CoursesCount = _db.Courses.Count();
        StudentsCount = _db.Students.Count();
        ActiveStudentsCount = _db.Attendances.Select(a => a.StudentId).Distinct().Count();
        TeachersCount = _db.Teachers.Count();
    }
}
