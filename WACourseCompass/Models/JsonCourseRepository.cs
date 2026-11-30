using System.Text.Encodings.Web;
using System.Text.Json;

namespace WACourseCompass.Models
{
    // Stores courses in App_Data/courses.json so editor changes survive restarts.
    // Replaces InMemoryCourseRepository; swap in a cloud version later with one line in Program.cs.
    public class JsonCourseRepository : ICourseRepository
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private readonly string _path;
        private readonly object _lock = new();
        private readonly List<Course> _courses;

        public JsonCourseRepository(IWebHostEnvironment env)
        {
            var dir = Path.Combine(env.ContentRootPath, "App_Data");
            Directory.CreateDirectory(dir);
            _path = Path.Combine(dir, "courses.json");
            _courses = File.Exists(_path)
                ? JsonSerializer.Deserialize<List<Course>>(File.ReadAllText(_path), Options) ?? new()
                : new();
        }

        public Task<List<Course>> GetAllCoursesAsync()
        {
            lock (_lock) return Task.FromResult(_courses.ToList());
        }

        public Task<Course?> GetCourseByIdAsync(int id)
        {
            lock (_lock) return Task.FromResult(_courses.FirstOrDefault(c => c.Id == id));
        }

        public Task<Course?> AddCourseAsync(Course course)
        {
            lock (_lock)
            {
                var existing = _courses.FirstOrDefault(c =>
                    string.Equals(c.Course_Name, course.Course_Name, StringComparison.OrdinalIgnoreCase));

                if (existing is not null)
                {
                    var duplicate = course.Colleges.Any(n => existing.Colleges.Any(e =>
                        string.Equals(e, n, StringComparison.OrdinalIgnoreCase)));
                    if (duplicate) return Task.FromResult<Course?>(null);

                    existing.Colleges.AddRange(course.Colleges);
                    foreach (var s in course.Strand)
                        if (!existing.Strand.Contains(s)) existing.Strand.Add(s);
                    Save();
                    return Task.FromResult<Course?>(existing);
                }

                course.Id = _courses.Count == 0 ? 1 : _courses.Max(c => c.Id) + 1;
                _courses.Add(course);
                Save();
                return Task.FromResult<Course?>(course);
            }
        }

        public Task<Course?> UpdateCourseAsync(Course course)
        {
            lock (_lock)
            {
                var existing = _courses.FirstOrDefault(c => c.Id == course.Id);
                if (existing is null) return Task.FromResult<Course?>(null);

                var clash = _courses.Any(c => c.Id != course.Id &&
                    string.Equals(c.Course_Name, course.Course_Name, StringComparison.OrdinalIgnoreCase));
                if (clash) return Task.FromResult<Course?>(null);

                existing.Degree = course.Degree;
                existing.Course_Name = course.Course_Name;
                existing.Course_Code = course.Course_Code;
                existing.Summary = course.Summary;
                existing.Course_Description = course.Course_Description;
                existing.Category = course.Category;
                existing.Duration = course.Duration;
                existing.Icon = course.Icon;
                existing.Color = course.Color;
                existing.Strand = course.Strand;
                existing.Careers = course.Careers;
                existing.Colleges = course.Colleges;
                Save();
                return Task.FromResult<Course?>(existing);
            }
        }

        public Task<bool> DeleteCourseAsync(int id)
        {
            lock (_lock)
            {
                var removed = _courses.RemoveAll(c => c.Id == id) > 0;
                if (removed) Save();
                return Task.FromResult(removed);
            }
        }

        private void Save() => File.WriteAllText(_path, JsonSerializer.Serialize(_courses, Options));
    }
}
