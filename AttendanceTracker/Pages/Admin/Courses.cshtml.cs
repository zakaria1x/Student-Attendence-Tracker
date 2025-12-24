using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AttendanceTracker.Data;
using AttendanceTracker.Models;

namespace AttendanceTracker.Pages.Admin;

[Authorize]
public class CoursesModel : PageModel
{
    private readonly AttendanceDbContext _db;
    
    [BindProperty]
    public AttendanceTracker.Models.Course EditingCourse { get; set; } = new();
    
    public List<AttendanceTracker.Models.Course> Courses { get; set; } = new();
    public List<AttendanceTracker.Models.Teacher> Teachers { get; set; } = new();
    public string? Message { get; set; }
    public bool ShowForm { get; set; }

    public CoursesModel(AttendanceDbContext db) => _db = db;

    public void OnGet()
    {
        if (User.FindFirst("role")?.Value != "Admin")
            throw new UnauthorizedAccessException();
            
        Courses = _db.Courses.Include(c => c.Teacher).ToList();
        Teachers = _db.Teachers.ToList();
    }

    public IActionResult OnPostAsync()
    {
        if (EditingCourse.Id > 0)
        {
            var existing = _db.Courses.Find(EditingCourse.Id);
            if (existing != null)
            {
                existing.Name = EditingCourse.Name;
                existing.Code = EditingCourse.Code;
                existing.TeacherId = EditingCourse.TeacherId;
            }
        }
        else
        {
            _db.Courses.Add(EditingCourse);
        }

        _db.SaveChanges();
        return RedirectToPage();
    }

    public IActionResult OnGetEdit(int id)
    {
        EditingCourse = _db.Courses.Find(id) ?? new();
        ShowForm = true;
        Courses = _db.Courses.Include(c => c.Teacher).ToList();
        Teachers = _db.Teachers.ToList();
        return Page();
    }

    public IActionResult OnGetDelete(int id)
    {
        var course = _db.Courses.Find(id);
        if (course != null)
        {
            _db.Courses.Remove(course);
            _db.SaveChanges();
            Message = "Course deleted successfully!";
        }
        return RedirectToPage();
    }

    public IActionResult OnGetCreate()
    {
        ShowForm = true;
        Courses = _db.Courses.Include(c => c.Teacher).ToList();
        Teachers = _db.Teachers.ToList();
        return Page();
    }
}
