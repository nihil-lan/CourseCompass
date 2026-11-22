using System.Text.Json;

public class Course
{
    public string Title { get; set; } = "";
    public string School { get; set; } = "";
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
            ? JsonSerializer.Deserialize<List<Course>>(File.ReadAllText(_path)) ?? new()
            : new();
    }

    public List<Course> All() { lock (_lock) return _courses.ToList(); }

    public void Add(Course c)
    {
        lock (_lock)
        {
            _courses.Add(c);
            File.WriteAllText(_path, JsonSerializer.Serialize(_courses));
        }
    }
}