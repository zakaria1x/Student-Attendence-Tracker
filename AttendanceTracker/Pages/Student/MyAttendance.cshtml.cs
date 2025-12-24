using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AttendanceTracker.Data;
using AttendanceTracker.Models;

namespace AttendanceTracker.Pages.Student;

[Authorize]
public class MyAttendanceModel : PageModel
{
    private readonly AttendanceDbContext _db;
    
    public List<CourseAttendanceGroup> CourseAttendances { get; set; } = new();

    public MyAttendanceModel(AttendanceDbContext db) => _db = db;

    public void OnGet()
    {
        if (User.FindFirst("role")?.Value != "Student")
            throw new UnauthorizedAccessException();

        var studentEmail = User.FindFirst("email")?.Value;
        var student = _db.Students.FirstOrDefault(s => s.Email == studentEmail);
        
        if (student != null)
        {
            var attendances = _db.Attendances
                .Where(a => a.StudentId == student.Id)
                .Include(a => a.Course)
                .ToList();

            CourseAttendances = attendances
                .GroupBy(a => a.CourseId)
                .Select(g => new CourseAttendanceGroup
                {
                    Course = _db.Courses.Find(g.Key),
                    Attendances = g.ToList()
                })
                .ToList();
        }
    }
}

public class CourseAttendanceGroup
{
    public Course? Course { get; set; }
    public List<Attendance> Attendances { get; set; } = new();
}
