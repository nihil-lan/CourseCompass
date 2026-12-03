using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WACourseCompass.Models;

namespace WACourseCompass.Controllers;

/// This is for the /courses/add endpoint, which is used to add new courses to the database. 
/// It is protected by an access code, which is stored in the appsettings.json file. The 
/// access code is hashed using PBKDF2 and compared to the supplied code using a constant-time 
/// comparison to prevent timing attacks.
 
// Sent by the editor's add/edit dialog
public record CourseInput(string? Degree, string Title, List<string>? Colleges, List<string>? Strands,
                          string Category, string Summary, string? Description, string Careers,
                          string? Duration = null, string? Icon = null, string? Color = null);

public class CourseController : Controller
{
    private static readonly string[] Strands =
        { "STEM", "ABM", "HUMSS", "TVL", "GAS", "Arts & Design", "AGRI-FISHERY", "Sports" };
    private static readonly string[] Categories =
        { "Technology", "Health & Medicine", "Engineering", "Business", "Arts & Design",
          "Social Sciences", "Education", "Agriculture & Environment", "Hospitality & Tourism" };
    private static readonly string[] Colors = { "violet", "blue", "mint", "peach", "yellow" };

    private static readonly string[] Icons =
        { "✦", "⌘", "+", "◉", "₱", "⌂", "✳", "⚙", "✎", "✿", "§", "▦" };

    private readonly ICourseRepository _repo;

    public CourseController(ICourseRepository repo)
    {
        _repo = repo;
    }

    // US-01, US-05, US-06: browse, filter and search page
    public async Task<IActionResult> Index()
    {
        var courses = await _repo.GetAllCoursesAsync();
        return View(courses);
    }

    // US-02: course detail page
    public async Task<IActionResult> ShowCourseCard(int id)
    {
        var course = await _repo.GetCourseByIdAsync(id);

        if (course == null)
        {
            Response.StatusCode = 404;
            return View("NotFound");
        }

        return View(course);
    }

    // US-08: editors add a course (the real lock is [Authorize], not the hidden button)
    [HttpPost("/courses/add")]
    [Authorize(Roles = "Editor")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add([FromBody] CourseInput input)
    {
        var course = Build(input);
        if (course is null) return BadRequest();

        var created = await _repo.AddCourseAsync(course);
        return created is null ? Conflict() : Ok();
    }

    // US-10: editors edit a course (degree, name, colleges, strands, careers, ...)
    [HttpPost("/courses/edit/{id:int}")]
    [Authorize(Roles = "Editor")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [FromBody] CourseInput input)
    {
        var course = Build(input);
        if (course is null) return BadRequest();

        if (await _repo.GetCourseByIdAsync(id) is null) return NotFound();

        var existing = await _repo.GetCourseByIdAsync(id);
        course.Id = id;
        course.Course_Code = existing!.Course_Code;   // the code is not editable in the dialog

        var updated = await _repo.UpdateCourseAsync(course);
        return updated is null ? Conflict() : Ok();
    }

    // US-09: editors remove a course
    [HttpPost("/courses/remove/{id:int}")]
    [Authorize(Roles = "Editor")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int id)
    {
        var removed = await _repo.DeleteCourseAsync(id);
        return removed ? Ok() : NotFound();
    }

    // Validates the editor's input and turns it into a Course. Returns null if anything is invalid.
    private static Course? Build(CourseInput? input)
    {
        if (input is null ||
            string.IsNullOrWhiteSpace(input.Title) || input.Title.Length > 80 ||
            string.IsNullOrWhiteSpace(input.Summary) || input.Summary.Length > 400 ||
            (input.Description?.Length ?? 0) > 1500 ||
            string.IsNullOrWhiteSpace(input.Careers) || input.Careers.Length > 200 ||
            (input.Degree?.Length ?? 0) > 60 ||
            !Categories.Contains(input.Category))
            return null;

        var strands = (input.Strands ?? new()).Distinct().ToList();
        if (strands.Count == 0 || strands.Any(s => !Strands.Contains(s))) return null;

        var colleges = (input.Colleges ?? new())
            .Select(c => c?.Trim() ?? "")
            .Where(c => c.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        if (colleges.Count == 0 || colleges.Count > 15 || colleges.Any(c => c.Length > 100)) return null;

        var careers = input.Careers
            .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();
        if (careers.Count == 0) return null;

        var duration = string.IsNullOrWhiteSpace(input.Duration) ? "4 years" : input.Duration.Trim();
        if (duration.Length > 30) return null;

        return new Course
        {
            Degree = input.Degree?.Trim() ?? "",
            Course_Name = input.Title.Trim(),
            Summary = input.Summary.Trim(),
            Course_Description = input.Description?.Trim() ?? "",
            Category = input.Category,
            Duration = duration,
            Icon = input.Icon is not null && Icons.Contains(input.Icon) ? input.Icon : "✳",
            Color = input.Color is not null && Colors.Contains(input.Color)
                ? input.Color
                : Colors[Random.Shared.Next(Colors.Length)],
            Strand = strands,
            Careers = careers,
            Colleges = colleges
        };
    }
}