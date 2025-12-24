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
public class MyCoursesModel : PageModel
{
    private readonly AttendanceDbContext _db;
    public List<Course> Courses { get; set; } = new();

    public MyCoursesModel(AttendanceDbContext db) => _db = db;

    public void OnGet()
    {
        if (User.FindFirst("role")?.Value != "Teacher")
            throw new UnauthorizedAccessException();

        var teacherEmail = User.FindFirst("email")?.Value;
        var teacher = _db.Teachers.FirstOrDefault(t => t.Email == teacherEmail);
        
        if (teacher != null)
        {
            Courses = _db.Courses.Where(c => c.TeacherId == teacher.Id).ToList();
        }
    }
}
