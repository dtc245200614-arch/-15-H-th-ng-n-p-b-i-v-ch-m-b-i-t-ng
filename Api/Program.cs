using Api;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("Default")
        ?? "Data Source=student.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    db.Database.EnsureCreated();
}

app.MapGet("/", () => "Submission API is running");

app.MapGet("/assignments", async (AppDbContext db) =>
    await db.Assignments.ToListAsync());

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    if (!db.Assignments.Any())
    {
        db.Assignments.Add(new Assignment
        {
            Title = "Bai 1 - Lap trinh C#",
            Description = "Viet chuong trinh tinh tong hai so."
        });
    }

    if (!db.Students.Any())
    {
        db.Students.Add(new Student
        {
            Name = "Sinh vien 01"
        });
    }

    db.SaveChanges();
}

app.Run();
app.MapPost("/assignments/{id:int}/submissions",
    async (int id, Submission input, AppDbContext db) =>
{
    if (!await db.Assignments.AnyAsync(a => a.Id == id))
        return Results.NotFound("Khong tim thay bai tap");

    if (!await db.Students.AnyAsync(s => s.Id == input.StudentId))
        return Results.BadRequest("Sinh vien khong ton tai");

    if (string.IsNullOrWhiteSpace(input.Content))
        return Results.BadRequest("Noi dung bai nop trong");

    var submission = new Submission
    {
        AssignmentId = id,
        StudentId = input.StudentId,
        Content = input.Content,
        SubmittedAt = DateTime.UtcNow,
        Status = "Submitted"
    };

    db.Submissions.Add(submission);
    await db.SaveChangesAsync();

    return Results.Ok(submission);
});