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
public class TeachersModel : PageModel
{
    private readonly AttendanceDbContext _db;

    [BindProperty]
    public AttendanceTracker.Models.Teacher EditingTeacher { get; set; } = new();

    public List<AttendanceTracker.Models.Teacher> Teachers { get; set; } = new();
    [TempData]
    public string? Message { get; set; }
    public bool ShowForm { get; set; }

    public TeachersModel(AttendanceDbContext db) => _db = db;

    public void OnGet()
    {
        if (User.FindFirst("role")?.Value != "Admin")
            throw new UnauthorizedAccessException();

        Teachers = _db.Teachers.ToList();
    }

    public IActionResult OnPostAsync()
    {
        if (EditingTeacher.Id > 0)
        {
            var existing = _db.Teachers.Find(EditingTeacher.Id);
            if (existing != null)
            {
                existing.Name = EditingTeacher.Name;
                // If email changed, update corresponding user
                if (!string.Equals(existing.Email, EditingTeacher.Email, StringComparison.OrdinalIgnoreCase))
                {
                    var other = _db.Users.FirstOrDefault(u => u.Email == EditingTeacher.Email);
                    if (other != null)
                    {
                        Message = "Email already in use by another account.";
                        return RedirectToPage();
                    }
                    var user = _db.Users.FirstOrDefault(u => u.Email == existing.Email && u.Role == "Teacher");
                    if (user != null)
                    {
                        user.Email = EditingTeacher.Email;
                    }
                    existing.Email = EditingTeacher.Email;
                }
            }
        }
        else
        {
            // Check email uniqueness
            if (_db.Users.Any(u => u.Email == EditingTeacher.Email))
            {
                Message = "Email already in use by another account.";
                return RedirectToPage();
            }

            _db.Teachers.Add(EditingTeacher);
            _db.SaveChanges();

            // Create a matching AppUser for login
            var password = GeneratePassword();
            var user = new AttendanceTracker.Models.AppUser
            {
                Email = EditingTeacher.Email,
                PasswordHash = password,
                Role = "Teacher"
            };
            _db.Users.Add(user);
            Message = $"Created teacher account: {user.Email} (password: {password})";
        }

        _db.SaveChanges();
        return RedirectToPage();
    }

    public IActionResult OnGetEdit(int id)
    {
        EditingTeacher = _db.Teachers.Find(id) ?? new();
        ShowForm = true;
        Teachers = _db.Teachers.ToList();
        return Page();
    }

    public IActionResult OnGetDelete(int id)
    {
        var t = _db.Teachers.Find(id);
        if (t != null)
        {
            // Remove any user account associated with this teacher's email
            var user = _db.Users.FirstOrDefault(u => u.Email == t.Email && u.Role == "Teacher");
            if (user != null)
                _db.Users.Remove(user);

            _db.Teachers.Remove(t);
            _db.SaveChanges();
            Message = "Teacher and associated user deleted successfully!";
        }
        return RedirectToPage();
    }

    public IActionResult OnGetCreate()
    {
        ShowForm = true;
        Teachers = _db.Teachers.ToList();
        return Page();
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
}
