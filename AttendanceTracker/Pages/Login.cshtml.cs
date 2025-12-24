using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AttendanceTracker.Data;

namespace AttendanceTracker.Pages;

public class LoginModel : PageModel
{
    private readonly AttendanceDbContext _db;
    public string? ErrorMessage { get; set; }

    [BindProperty]
    public string Email { get; set; } = "";

    [BindProperty]
    public string Password { get; set; } = "";

    [BindProperty]
    public string SelectedRole { get; set; } = "Student";

    public LoginModel(AttendanceDbContext db) => _db = db;

    public async Task<IActionResult> OnPostAsync()
    {
        var user = _db.Users.FirstOrDefault(u => u.Email == Email && u.PasswordHash == Password);

        if (user == null || user.Role != SelectedRole)
        {
            ErrorMessage = "Invalid email, password, or role.";
            return Page();
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim("role", user.Role),
            new Claim("email", user.Email)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        return user.Role switch
        {
            "Admin" => Redirect("/Admin/Index"),
            "Teacher" => RedirectToPage("/Teacher/MyCourses"),
            "Student" => RedirectToPage("/Student/MyAttendance"),
            _ => RedirectToPage("/Login")
        };
    }
}
