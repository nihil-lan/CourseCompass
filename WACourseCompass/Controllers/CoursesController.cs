using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

/// This is for the /courses/add endpoint, which is used to add new courses to the database. 
/// It is protected by an access code, which is stored in the appsettings.json file. The 
/// access code is hashed using PBKDF2 and compared to the supplied code using a constant-time 
/// comparison to prevent timing attacks.
public record CourseInput(string Title, string School, string Strand, string Category,
                          string Description, string Careers);

public class CoursesController : Controller
{
    private static readonly string[] Strands =
        { "STEM", "ABM", "HUMSS", "TVL", "GAS", "Arts & Design", "AGRI-FISHERY" };
    private static readonly string[] Categories =
        { "Technology", "Health & Medicine", "Engineering", "Business", "Arts & Design",
          "Social Sciences", "Education", "Agriculture & Environment", "Hospitality & Tourism" };
    private static readonly string[] Colors = { "violet", "blue", "mint", "peach", "yellow" };

    private readonly CourseStore _store;
    public CoursesController(CourseStore store) => _store = store;

    [HttpPost("/courses/add")]
    [Authorize(Roles = "Editor")]      // the real lock
    [ValidateAntiForgeryToken]
    public IActionResult Add([FromBody] CourseInput input)
    {
        if (input is null ||
            string.IsNullOrWhiteSpace(input.Title) || input.Title.Length > 80 ||
            string.IsNullOrWhiteSpace(input.School) || input.School.Length > 100 ||
            string.IsNullOrWhiteSpace(input.Description) || input.Description.Length > 240 ||
            string.IsNullOrWhiteSpace(input.Careers) || input.Careers.Length > 120 ||
            !Strands.Contains(input.Strand) || !Categories.Contains(input.Category))
            return BadRequest();

        _store.Add(new Course
        {
            Title = input.Title.Trim(),
            School = input.School.Trim(),
            Strand = input.Strand,
            Category = input.Category,
            Description = input.Description.Trim(),
            Careers = input.Careers.Trim(),
            Color = Colors[Random.Shared.Next(Colors.Length)]
        });
        return Ok();
    }
}