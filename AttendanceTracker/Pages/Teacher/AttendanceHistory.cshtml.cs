using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AttendanceTracker.Data;
using AttendanceTracker.Models;

namespace AttendanceTracker.Pages.Teacher;

[Authorize]
public class AttendanceHistoryModel : PageModel
{
    private readonly AttendanceDbContext _db;
    
    public Course? Course { get; set; }
    public List<AttendanceTracker.Models.Attendance> Attendances { get; set; } = new();
    public List<DateTime> UniqueDates { get; set; } = new();

    public AttendanceHistoryModel(AttendanceDbContext db) => _db = db;

    public void OnGet(int courseId)
    {
        if (User.FindFirst("role")?.Value != "Teacher")
            throw new UnauthorizedAccessException();

        Course = _db.Courses.Find(courseId);
        Attendances = _db.Attendances
            .Where(a => a.CourseId == courseId)
            .Include(a => a.Student)
            .OrderByDescending(a => a.Date)
            .ToList();

        UniqueDates = Attendances.Select(a => a.Date.Date).Distinct().OrderByDescending(d => d).ToList();
    }
}
