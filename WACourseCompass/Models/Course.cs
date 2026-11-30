namespace WACourseCompass.Models;

public class Course
{
    public int Id { get; set; }
    public string Degree { get; set; } = "Bachelor of Science in";   // shown above the course name, editors can change it
    public string Course_Name { get; set; } = "";
    public string Course_Code { get; set; } = "";
    public string Summary { get; set; } = "";
    public string Course_Description { get; set; } = "";
    public string Category { get; set; } = "";        // area of interest (used by the explorer filters)
    public string Duration { get; set; } = "4 years";
    public string Icon { get; set; } = "✳";
    public string Color { get; set; } = "violet";
    public List<string> Strand { get; set; } = new();
    public List<string> Careers { get; set; } = new();
    public List<string> Colleges { get; set; } = new();
}
