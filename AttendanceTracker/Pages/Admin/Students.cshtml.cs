using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AttendanceTracker.Data;
using AttendanceTracker.Models;

namespace AttendanceTracker.Pages.Admin;

[Authorize]
public class StudentsModel : PageModel
{
    private readonly AttendanceDbContext _db;

    [BindProperty]
    public AttendanceTracker.Models.Student EditingStudent { get; set; } = new();

    public List<AttendanceTracker.Models.Student> Students { get; set; } = new();
    [TempData]
    public string? Message { get; set; }
    public bool ShowForm { get; set; }

    public StudentsModel(AttendanceDbContext db) => _db = db;

    public void OnGet()
    {
        if (User.FindFirst("role")?.Value != "Admin")
            throw new UnauthorizedAccessException();

        Students = _db.Students.ToList();
    }

    public IActionResult OnPostAsync()
    {
        if (EditingStudent.Id > 0)
        {
            var existing = _db.Students.Find(EditingStudent.Id);
            if (existing != null)
            {
                existing.Name = EditingStudent.Name;
                existing.RollNumber = EditingStudent.RollNumber;
                // If email changed, update corresponding user record
                if (!string.Equals(existing.Email, EditingStudent.Email, StringComparison.OrdinalIgnoreCase))
                {
                    var other = _db.Users.FirstOrDefault(u => u.Email == EditingStudent.Email);
                    if (other != null)
                    {
                        Message = "Email already in use by another account.";
                        return RedirectToPage();
                    }
                    var user = _db.Users.FirstOrDefault(u => u.Email == existing.Email);
                    if (user != null)
                    {
                        user.Email = EditingStudent.Email;
                    }
                    existing.Email = EditingStudent.Email;
                }
            }
        }
        else
        {
            // Check email uniqueness
            if (_db.Users.Any(u => u.Email == EditingStudent.Email))
            {
                Message = "Email already in use by another account.";
                return RedirectToPage();
            }

            _db.Students.Add(EditingStudent);
            _db.SaveChanges();

            // Create a matching AppUser for login
            var password = GeneratePassword();
            var user = new AttendanceTracker.Models.AppUser
            {
                Email = EditingStudent.Email,
                PasswordHash = password,
                Role = "Student"
            };
            _db.Users.Add(user);
            Message = $"Created student account: {user.Email} (password: {password})";
        }

        _db.SaveChanges();
        return RedirectToPage();
    }

    public IActionResult OnGetEdit(int id)
    {
        EditingStudent = _db.Students.Find(id) ?? new();
        ShowForm = true;
        Students = _db.Students.ToList();
        return Page();
    }

    public IActionResult OnGetDelete(int id)
    {
        var student = _db.Students.Find(id);
        if (student != null)
        {
            // Remove any user account associated with this student's email
            var user = _db.Users.FirstOrDefault(u => u.Email == student.Email && u.Role == "Student");
            if (user != null)
                _db.Users.Remove(user);

            _db.Students.Remove(student);
            _db.SaveChanges();
            Message = "Student and associated user deleted successfully!";
        }
        return RedirectToPage();
    }

    private static string GeneratePassword(int length = 10)
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789";
        var data = new byte[length];
        using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
        rng.GetBytes(data);
        var result = new char[length];
        for (int i = 0; i < length; i++)
        {
            result[i] = chars[data[i] % chars.Length];
        }
        return new string(result);
    }

    public IActionResult OnGetCreate()
    {
        ShowForm = true;
        Students = _db.Students.ToList();
        return Page();
    }
}
