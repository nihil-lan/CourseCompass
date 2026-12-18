using Microsoft.EntityFrameworkCore;
using WACourseCompass.Models;

namespace WACourseCompass.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Course> Courses { get; set; }
    public DbSet<CourseStrand> CourseStrands { get; set; }
    public DbSet<CourseCareer> CourseCareers { get; set; }
    public DbSet<CourseCollege> CourseColleges { get; set; }

    protected override void OnModelCreating(ModelBuilder model)
    {
        var courses = model.Entity<Course>();
        courses.Property(c => c.Degree).IsRequired(false);
        courses.HasIndex(c => c.Course_Name).HasDatabaseName("IX_Courses_Name");

        // Position keeps each list in the order the editor entered it.
        // Each row belongs to one course and is deleted with that course.
        var strands = model.Entity<CourseStrand>();
        strands.ToTable("CourseStrands", table =>   
            table.HasCheckConstraint("CK_CourseStrands_Position", "[Position] >= 0"));
        strands.HasKey(row => new { row.CourseId, row.Position });
        strands.Property(row => row.Value).HasColumnName("Strand").HasMaxLength(400);
        strands.HasIndex(row => row.Value).HasDatabaseName("IX_CourseStrands_Strand");
        courses.HasMany(c => c.StrandRows).WithOne()
            .HasForeignKey(row => row.CourseId).OnDelete(DeleteBehavior.Cascade);

        var careers = model.Entity<CourseCareer>();
        careers.ToTable("CourseCareers", table =>
            table.HasCheckConstraint("CK_CourseCareers_Position", "[Position] >= 0"));
        careers.HasKey(row => new { row.CourseId, row.Position });
        careers.Property(row => row.Value).HasColumnName("Career").HasMaxLength(400);
        careers.HasIndex(row => row.Value).HasDatabaseName("IX_CourseCareers_Career");
        courses.HasMany(c => c.CareerRows).WithOne()
            .HasForeignKey(row => row.CourseId).OnDelete(DeleteBehavior.Cascade);

        var colleges = model.Entity<CourseCollege>();
        colleges.ToTable("CourseColleges", table =>
            table.HasCheckConstraint("CK_CourseColleges_Position", "[Position] >= 0"));
        colleges.HasKey(row => new { row.CourseId, row.Position });
        colleges.Property(row => row.Value).HasColumnName("College").HasMaxLength(400);
        colleges.HasIndex(row => row.Value).HasDatabaseName("IX_CourseColleges_College");
        courses.HasMany(c => c.CollegeRows).WithOne()
            .HasForeignKey(row => row.CourseId).OnDelete(DeleteBehavior.Cascade);
    }
}
