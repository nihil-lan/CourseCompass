using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WACourseCompass.Migrations
{
    /// <inheritdoc />
    public partial class InitialCourseCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Degree = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Course_Name = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Course_Code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Course_Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Duration = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Color = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CourseCareers",
                columns: table => new
                {
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    Position = table.Column<int>(type: "int", nullable: false),
                    Career = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseCareers", x => new { x.CourseId, x.Position });
                    table.CheckConstraint("CK_CourseCareers_Position", "[Position] >= 0");
                    table.ForeignKey(
                        name: "FK_CourseCareers_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CourseColleges",
                columns: table => new
                {
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    Position = table.Column<int>(type: "int", nullable: false),
                    College = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseColleges", x => new { x.CourseId, x.Position });
                    table.CheckConstraint("CK_CourseColleges_Position", "[Position] >= 0");
                    table.ForeignKey(
                        name: "FK_CourseColleges_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CourseStrands",
                columns: table => new
                {
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    Position = table.Column<int>(type: "int", nullable: false),
                    Strand = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseStrands", x => new { x.CourseId, x.Position });
                    table.CheckConstraint("CK_CourseStrands_Position", "[Position] >= 0");
                    table.ForeignKey(
                        name: "FK_CourseStrands_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CourseCareers_Career",
                table: "CourseCareers",
                column: "Career");

            migrationBuilder.CreateIndex(
                name: "IX_CourseColleges_College",
                table: "CourseColleges",
                column: "College");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_Name",
                table: "Courses",
                column: "Course_Name");

            migrationBuilder.CreateIndex(
                name: "IX_CourseStrands_Strand",
                table: "CourseStrands",
                column: "Strand");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CourseCareers");

            migrationBuilder.DropTable(
                name: "CourseColleges");

            migrationBuilder.DropTable(
                name: "CourseStrands");

            migrationBuilder.DropTable(
                name: "Courses");
        }
    }
}
