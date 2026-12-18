using System.ComponentModel.DataAnnotations;

namespace WACourseCompass.Models;

// Fields submitted by the add and edit forms.
public class CourseInput
{
    [StringLength(60)]
    public string? Degree { get; set; }

    [Required, StringLength(80)]
    public string Title { get; set; } = "";

    public List<string> Colleges { get; set; } = new();
    public List<string> Strands { get; set; } = new();

    [Required]
    public string Category { get; set; } = "";

    [Required, StringLength(400)]
    public string Summary { get; set; } = "";

    [StringLength(1500)]
    public string? Description { get; set; }

    [Required, StringLength(4000)]
    public string Careers { get; set; } = "";

    [StringLength(200)]
    public string? Duration { get; set; }
    public string? Icon { get; set; }
    public string? Color { get; set; }
    public bool CareersByLine { get; set; }

    private static readonly string[] AllowedStrands =
        { "STEM", "ABM", "HUMSS", "TVL", "GAS", "Arts and Design", "AGRI-FISHERY", "Sports" };
    private static readonly string[] Categories =
        { "Technology", "Health & Medicine", "Engineering", "Business", "Arts & Design",
          "Social Sciences", "Education", "Agriculture & Environment", "Hospitality & Tourism" };
    private static readonly string[] Colors = { "violet", "blue", "mint", "peach", "yellow" };
    private static readonly string[] Icons =
        { "✦", "⌘", "+", "◉", "₱", "⌂", "✳", "⚙", "✎", "✿", "§", "▦" };

    // MVC checks the annotations first. These rules apply to individual list items.
    public Course? ToCourse()
    {
        if (!Categories.Contains(Category, StringComparer.OrdinalIgnoreCase)) return null;
        if (Strands == null || Strands.Count == 0 || Colleges == null) return null;

        foreach (string strand in Strands)
        {
            if (!AllowedStrands.Contains(strand)) return null;
        }

        var schools = new List<string>();
        foreach (string school in Colleges)
        {
            if (string.IsNullOrWhiteSpace(school)) continue;
            string name = school.Trim();
            if (name.Length > 100) return null;
            if (!schools.Contains(name, StringComparer.OrdinalIgnoreCase))
                schools.Add(name);
        }
        if (schools.Count == 0 || schools.Count > 50) return null;

        // New forms use one career per line. Older forms used commas and semicolons.
        char[] separators = CareersByLine ? new[] { '\r', '\n' } : new[] { ',', ';' };
        var jobs = Careers.Split(separators, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (jobs.Length == 0 || jobs.Any(job => job.Length > 400)) return null;

        return new Course
        {
            Degree = Degree?.Trim() ?? "",
            Course_Name = Title.Trim(),
            Summary = Summary.Trim(),
            Course_Description = Description?.Trim() ?? "",
            Category = Category,
            Duration = string.IsNullOrWhiteSpace(Duration) ? "4 years" : Duration.Trim(),
            Icon = Icon != null && Icons.Contains(Icon) ? Icon : "✳",
            Color = Color != null && Colors.Contains(Color) ? Color : Colors[Random.Shared.Next(Colors.Length)],
            Strand = Strands.Distinct().ToList(),
            Careers = jobs.ToList(),
            Colleges = schools
        };
    }
}
