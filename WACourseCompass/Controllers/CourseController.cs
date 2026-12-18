using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WACourseCompass.Models;

namespace WACourseCompass.Controllers;

public class CourseController : Controller
{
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
        if (input == null || !ModelState.IsValid) return BadRequest();
        var course = input.ToCourse();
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
        if (input == null || !ModelState.IsValid) return BadRequest();
        var course = input.ToCourse();
        if (course is null) return BadRequest();

        var existing = await _repo.GetCourseByIdAsync(id);
        if (existing is null) return NotFound();
        course.Id = id;
        course.Course_Code = existing.Course_Code;   // the code is not editable in the dialog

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
}
