namespace WACourseCompass.Models
{
    // Interface for the course repository (the contract the controllers depend on)
    public interface ICourseRepository
    {
        Task<List<Course>> GetAllCoursesAsync();
        Task<Course?> GetCourseByIdAsync(int id);

        // Editor operations.
        // AddCourseAsync returns null when the same course is already listed for that college.
        // If the course name already exists with a different college, the college is added to it.
        Task<Course?> AddCourseAsync(Course course);
        // Replaces the editable fields of an existing course. Returns null if another course already has the same name.
        Task<Course?> UpdateCourseAsync(Course course);
        Task<bool> DeleteCourseAsync(int id);
    }
}
