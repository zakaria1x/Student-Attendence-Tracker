using System;
using System.Linq;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using AttendanceTracker.Data;

var builder = WebApplication.CreateBuilder(args);

// Add EF Core
builder.Services.AddDbContext<AttendanceDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.LogoutPath = "/Logout";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
    });

builder.Services.AddAuthorization();
builder.Services.AddRazorPages();

var app = builder.Build();

// Auto-create database and seed data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AttendanceDbContext>();
    db.Database.EnsureCreated();

    if (!db.Users.Any())
    {
        // Seed users (password: password123)
        db.Users.AddRange(
            new AttendanceTracker.Models.AppUser { Email = "admin@school.com", PasswordHash = "password123", Role = "Admin" },
            new AttendanceTracker.Models.AppUser { Email = "teacher@school.com", PasswordHash = "password123", Role = "Teacher" },
            new AttendanceTracker.Models.AppUser { Email = "student@school.com", PasswordHash = "password123", Role = "Student" }
        );

        var teacher = new AttendanceTracker.Models.Teacher { Name = "John Smith", Email = "teacher@school.com" };
        db.Teachers.Add(teacher);
        db.SaveChanges();

        db.Courses.AddRange(
            new AttendanceTracker.Models.Course { Name = "Mathematics", Code = "MATH101", TeacherId = teacher.Id },
            new AttendanceTracker.Models.Course { Name = "Physics", Code = "PHY101", TeacherId = teacher.Id }
        );

        var students = new[]
        {
            new AttendanceTracker.Models.Student { Name = "Alice Johnson", RollNumber = "STU001", Email = "student@school.com" },
            new AttendanceTracker.Models.Student { Name = "Bob Williams", RollNumber = "STU002", Email = "bob@school.com" },
            new AttendanceTracker.Models.Student { Name = "Carol Davis", RollNumber = "STU003", Email = "carol@school.com" }
        };
        db.Students.AddRange(students);
        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
// redirect root to login for a friendly default page
app.MapGet("/", ctx => { ctx.Response.Redirect("/Login"); return System.Threading.Tasks.Task.CompletedTask; });
// Serve a tiny inline SVG as the favicon to avoid 404s for /favicon.ico
app.MapGet("/favicon.ico", ctx =>
{
    ctx.Response.ContentType = "image/svg+xml";
    var svg = "<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 64 64'><rect width='64' height='64' fill='#111827'/><rect x='4' y='4' width='56' height='56' rx='8' fill='url(%23g)' /><defs><linearGradient id='g' x1='0' x2='1' y1='0' y2='1'><stop offset='0' stop-color='%23ff77b4'/><stop offset='1' stop-color='%23ff4da6'/></linearGradient></defs><text x='50%' y='56%' font-size='30' text-anchor='middle' fill='white' font-family='Arial' font-weight='700'>AT</text></svg>";
    return ctx.Response.WriteAsync(svg);
});
app.MapRazorPages();

app.Run("http://localhost:5000");
