using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

public record CourseInput(
    string Title,
    string School,
    string Strand,
    string Category,
    string Description,
    string Careers
);

public class CoursesController : Controller
{
    private static readonly string[] Strands =
    {
        "STEM", "ABM", "HUMSS", "TVL",
        "GAS", "Arts & Design", "AGRI-FISHERY"
    };

    private static readonly string[] Categories =
    {
        "Technology", "Health & Medicine",
        "Engineering", "Business",
        "Arts & Design", "Social Sciences",
        "Education", "Agriculture & Environment",
        "Hospitality & Tourism"
    };

    private static readonly string[] Colors =
    {
        "violet", "blue", "mint", "peach", "yellow"
    };

    private readonly CourseStore _store;

    public CoursesController(CourseStore store)
    {
        _store = store;
    }

    [HttpPost("/courses/add")]
    [Authorize(Roles = "Editor")]
    [ValidateAntiForgeryToken]
    public IActionResult Add([FromBody] CourseInput input)
    {
        if (input == null ||
            string.IsNullOrWhiteSpace(input.Title) ||
            string.IsNullOrWhiteSpace(input.School) ||
            string.IsNullOrWhiteSpace(input.Description) ||
            string.IsNullOrWhiteSpace(input.Careers) ||
            !Strands.Contains(input.Strand) ||
            !Categories.Contains(input.Category))
        {
            return BadRequest("Please complete all fields.");
        }

        var course = new Course
        {
            Title = input.Title.Trim(),
            Schools = new List<string>
            {
                input.School.Trim()
            },
            Strand = input.Strand,
            Category = input.Category,
            Description = input.Description.Trim(),
            Careers = input.Careers.Trim(),
            Color = Colors[Random.Shared.Next(Colors.Length)]
        };

        _store.AddOrUpdate(course);

        return Ok(new
        {
            message = "Course successfully saved."
        });
    }

    [HttpGet("/courses/details/{title}")]
    public IActionResult Details(string title)
    {
        var course = _store.GetByTitle(title);

        if (course == null)
        {
            return NotFound();
        }

        return View(course);
    }

}
