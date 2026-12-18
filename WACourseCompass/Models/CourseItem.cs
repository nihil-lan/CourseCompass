namespace WACourseCompass.Models;

public abstract class CourseItem
{
    public int CourseId { get; set; }
    public int Position { get; set; }
    public string Value { get; set; } = "";
}

public sealed class CourseStrand : CourseItem { }
public sealed class CourseCareer : CourseItem { }
public sealed class CourseCollege : CourseItem { }
