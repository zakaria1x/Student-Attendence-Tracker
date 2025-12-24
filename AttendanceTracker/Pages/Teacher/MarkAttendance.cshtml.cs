using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AttendanceTracker.Data;
using AttendanceTracker.Models;

namespace AttendanceTracker.Pages.Teacher;

[Authorize]
public class MarkAttendanceModel : PageModel
{
    private readonly AttendanceDbContext _db;
    
    public Course? Course { get; set; }
    public List<AttendanceTracker.Models.Student> Students { get; set; } = new();
    public string? Message { get; set; }

    [BindProperty]
    public DateTime AttendanceDate { get; set; } = DateTime.Today;

    public MarkAttendanceModel(AttendanceDbContext db) => _db = db;

    public void OnGet(int courseId)
    {
        if (User.FindFirst("role")?.Value != "Teacher")
            throw new UnauthorizedAccessException();

        Course = _db.Courses.Find(courseId);
        Students = _db.Students.ToList();
    }

    public IActionResult OnPost(int courseId, string[] statuses)
    {
        if (User.FindFirst("role")?.Value != "Teacher")
            throw new UnauthorizedAccessException();

        var students = _db.Students.ToList();

        for (int i = 0; i < students.Count; i++)
        {
            var attendance = new Attendance
            {
                StudentId = students[i].Id,
                CourseId = courseId,
                Date = AttendanceDate,
                Status = statuses[i]
            };
            _db.Attendances.Add(attendance);
        }

        _db.SaveChanges();
        Message = "Attendance marked successfully!";
        
        Course = _db.Courses.Find(courseId);
        Students = _db.Students.ToList();
        return Page();
    }
}
