using System.Data;
using Microsoft.EntityFrameworkCore;
using WACourseCompass.Data;

namespace WACourseCompass.Models;

public class EfCourseRepository : ICourseRepository
{
    private readonly ApplicationDbContext _db;

    public EfCourseRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    private IQueryable<Course> CoursesWithDetails()
    {
        // Load the lists separately so each career isn't repeated for every college.
        return _db.Courses
            .Include(c => c.StrandRows)
            .Include(c => c.CareerRows)
            .Include(c => c.CollegeRows)
            .AsSplitQuery();
    }

    private static void ReadLists(Course course)
    {
        course.Degree ??= "";
        course.Strand = course.StrandRows.OrderBy(row => row.Position).Select(row => row.Value).ToList();
        course.Careers = course.CareerRows.OrderBy(row => row.Position).Select(row => row.Value).ToList();
        course.Colleges = course.CollegeRows.OrderBy(row => row.Position).Select(row => row.Value).ToList();
    }

    public async Task<List<Course>> GetAllCoursesAsync()
    {
        // Keep the course and its three lists consistent during the separate reads.
        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead);
        var courses = await CoursesWithDetails().AsNoTracking().OrderBy(c => c.Id).ToListAsync();
        await transaction.CommitAsync();

        foreach (var course in courses)
        {
            ReadLists(course);
        }
        return courses;
    }

    public async Task<Course?> GetCourseByIdAsync(int id)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead);
        var course = await CoursesWithDetails().AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        await transaction.CommitAsync();

        if (course == null) return null;
        ReadLists(course);
        return course;
    }

    public async Task<Course?> AddCourseAsync(Course course)
    {
        // Keep the duplicate check and save together, even if two editors submit at once.
        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var existing = await CoursesWithDetails().OrderBy(c => c.Id)
            .FirstOrDefaultAsync(c => c.Course_Name == course.Course_Name);

        if (existing == null)
        {
            course.Id = 0;
            WriteLists(course);
            _db.Courses.Add(course);
        }
        else
        {
            ReadLists(existing);
            foreach (string college in course.Colleges)
            {
                if (existing.Colleges.Contains(college, StringComparer.OrdinalIgnoreCase))
                    return null;
            }

            existing.Colleges.AddRange(course.Colleges);
            foreach (string strand in course.Strand)
            {
                if (!existing.Strand.Contains(strand))
                    existing.Strand.Add(strand);
            }
            course = existing;
            WriteLists(course);
        }

        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
        return course;
    }

    public async Task<Course?> UpdateCourseAsync(Course course)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var existing = await CoursesWithDetails().FirstOrDefaultAsync(c => c.Id == course.Id);
        if (existing == null) return null;

        // Some original courses share a title. Check for conflicts only on a rename.
        bool renamed = !string.Equals(existing.Course_Name, course.Course_Name, StringComparison.OrdinalIgnoreCase);
        if (renamed && await _db.Courses.AnyAsync(c => c.Course_Name == course.Course_Name && c.Id != course.Id))
            return null;

        existing.Course_Name = course.Course_Name;
        existing.Course_Code = course.Course_Code;
        existing.Degree = course.Degree;
        existing.Category = course.Category;
        existing.Duration = course.Duration;
        existing.Summary = course.Summary;
        existing.Course_Description = course.Course_Description;
        existing.Icon = course.Icon;
        existing.Color = course.Color;
        existing.Strand = course.Strand;
        existing.Careers = course.Careers;
        existing.Colleges = course.Colleges;
        WriteLists(existing);

        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
        return existing;
    }

    private static void WriteLists(Course course)
    {
        // Each list starts at position zero. EF saves the changes together.
        course.StrandRows.Clear();
        foreach (string value in course.Strand)
        {
            course.StrandRows.Add(new CourseStrand { Position = course.StrandRows.Count, Value = value });
        }

        course.CareerRows.Clear();
        foreach (string value in course.Careers)
        {
            course.CareerRows.Add(new CourseCareer { Position = course.CareerRows.Count, Value = value });
        }

        course.CollegeRows.Clear();
        foreach (string value in course.Colleges)
        {
            course.CollegeRows.Add(new CourseCollege { Position = course.CollegeRows.Count, Value = value });
        }
    }

    public async Task<bool> DeleteCourseAsync(int id)
    {
        // SQL Server also deletes the linked strands, careers and colleges.
        int deleted = await _db.Courses.Where(c => c.Id == id).ExecuteDeleteAsync();
        return deleted == 1;
    }
}
