using System.ComponentModel.DataAnnotations;
using WACourseCompass.Models;

namespace WACourseCompass.Tests;

public class CourseInputTests
{
    private static CourseInput SampleForm()
    {
        return new CourseInput
        {
            Title = "Computer Science",
            Category = "Technology",
            Summary = "Study software and computing.",
            Colleges = new List<string> { "Example University" },
            Strands = new List<string> { "STEM" },
            Careers = "Developer, Analyst"
        };
    }

    [Test]
    public void BlankTitleFailsValidation()
    {
        var form = SampleForm();
        form.Title = "   ";

        var errors = new List<ValidationResult>();
        Validator.TryValidateObject(form, new ValidationContext(form), errors, true);

        Assert.That(errors.Any(e => e.MemberNames.Contains(nameof(form.Title))), Is.True);
    }

    [Test]
    public void DuplicateSchoolsAreCombined()
    {
        var form = SampleForm();
        form.Colleges.Add(" example university ");

        var course = form.ToCourse();

        Assert.That(course!.Colleges, Is.EqualTo(new[] { "Example University" }));
    }

    [Test]
    public void UnknownStrandIsRejected()
    {
        var form = SampleForm();
        form.Strands.Add("Unknown");

        var course = form.ToCourse();

        Assert.That(course, Is.Null);
    }

    [Test]
    public void NewEditorKeepsCommasInsideCareerNames()
    {
        var form = SampleForm();
        form.CareersByLine = true;
        form.Careers = "Governance, Risk, and Compliance (GRC) Analyst\nDeveloper";

        var course = form.ToCourse();

        Assert.That(course!.Careers, Is.EqualTo(new[] { "Governance, Risk, and Compliance (GRC) Analyst", "Developer" }));
    }

    [Test]
    public void OlderEditorStillAcceptsCommaSeparatedCareers()
    {
        var form = SampleForm();

        var course = form.ToCourse();

        Assert.That(course!.Careers, Is.EqualTo(new[] { "Developer", "Analyst" }));
    }

    [Test]
    public void CareerCannotExceedDatabaseColumnLength()
    {
        var form = SampleForm();
        form.Careers = new string('a', 401);

        var course = form.ToCourse();

        Assert.That(course, Is.Null);
    }

    [Test]
    public void BlankDurationUsesFourYears()
    {
        var form = SampleForm();
        form.Duration = " ";

        var course = form.ToCourse();

        Assert.That(course!.Duration, Is.EqualTo("4 years"));
    }
}
