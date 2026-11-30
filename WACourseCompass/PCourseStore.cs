using System.Text.Json;
using System.Text.Json.Serialization;

public class Course
{
    public string Title { get; set; } = "";

    public List<string> Schools { get; set; } = new();

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]

    public string School
    {
        get => Schools.FirstOrDefault() ?? "";
        set
        {
            if (!string.IsNullOrWhiteSpace(value) &&
                !Schools.Contains(value.Trim(),
                    StringComparer.OrdinalIgnoreCase))
            {
                Schools.Add(value.Trim());
            }
        }
    }

    public string Strand { get; set; } = "";
    public string Category { get; set; } = "";
    public string Description { get; set; } = "";
    public string Careers { get; set; } = "";
    public string Duration { get; set; } = "4 years";
    public string Icon { get; set; } = "✳";
    public string Color { get; set; } = "violet";
}

public class CourseStore
{
    private readonly string _path;
    private readonly object _lock = new();
    private readonly List<Course> _courses;

    public CourseStore(IWebHostEnvironment env)
    {
        var dir = Path.Combine(env.ContentRootPath, "App_Data");

        Directory.CreateDirectory(dir);

        _path = Path.Combine(dir, "courses.json");

        _courses = File.Exists(_path)
            ? JsonSerializer.Deserialize<List<Course>>(
                File.ReadAllText(_path)) ?? new()
            : new();

        // Combine duplicate programs from the old JSON.
        var grouped = _courses
            .GroupBy(c => c.Title.Trim(),
                StringComparer.OrdinalIgnoreCase)
            .Select(group =>
            {
                var first = group.First();

                first.Schools = group
                    .SelectMany(c => c.Schools)
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                return first;
            })
            .ToList();

        _courses.Clear();
        _courses.AddRange(grouped);

        Save();
    }

    public List<Course> All()
    {
        lock (_lock)
        {
            return _courses.ToList();
        }
    }

    public Course? GetByTitle(string title)
    {
        lock (_lock)
        {
            return _courses.FirstOrDefault(c =>
                string.Equals(c.Title, title,
                    StringComparison.OrdinalIgnoreCase));
        }
    }

    // Adds a new program OR adds a school to an existing program.
    public void AddOrUpdate(Course course)
    {
        lock (_lock)
        {
            var existing = _courses.FirstOrDefault(c =>
                string.Equals(c.Title, course.Title,
                    StringComparison.OrdinalIgnoreCase));

            if (existing != null)
            {
                if (!existing.Schools.Contains(
                    course.Schools.First(),
                    StringComparer.OrdinalIgnoreCase))
                {
                    existing.Schools.Add(course.Schools.First());
                }
            }
            else
            {
                _courses.Add(course);
            }

            Save();
        }
    }

    private void Save()
    {
        File.WriteAllText(
            _path,
            JsonSerializer.Serialize(_courses,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                })
        );
    }
}