using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WACourseCompass.Models;

public class Course
{
    internal List<CourseStrand> StrandRows { get; } = new();
    internal List<CourseCareer> CareerRows { get; } = new();
    internal List<CourseCollege> CollegeRows { get; } = new();

    public int Id { get; set; }
    [MaxLength(200)]
    public string Degree { get; set; } = "Bachelor of Science in";   // shown above the course name, editors can change it
    [MaxLength(300)]
    public string Course_Name { get; set; } = "";
    [MaxLength(100)]
    public string Course_Code { get; set; } = "";
    public string Summary { get; set; } = "";
    public string Course_Description { get; set; } = "";
    [MaxLength(200)]
    public string Category { get; set; } = "";        // area of interest (used by the explorer filters)
    [MaxLength(200)]
    public string Duration { get; set; } = "4 years";
    [MaxLength(100)]
    public string Icon { get; set; } = "✳";
    [MaxLength(100)]
    public string Color { get; set; } = "violet";
    [NotMapped]
    public List<string> Strand { get; set; } = new();
    [NotMapped]
    public List<string> Careers { get; set; } = new();
    [NotMapped]
    public List<string> Colleges { get; set; } = new();
}
