using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace online_corse.Migrations
{
    public partial class initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    CourseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CoursePrice = table.Column<int>(type: "int", nullable: false),
                    Instructor = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.CourseId);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    StudentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Average = table.Column<double>(type: "float", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.StudentId);
                    table.ForeignKey(
                        name: "FK_Students_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "CourseId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "CourseId", "CourseName", "CoursePrice", "Instructor" },
                values: new object[,]
                {
                    { 1, "Data Structures", 280, "Dr. Alan Turing" },
                    { 2, "Database Systems", 320, "Dr. Grace Hopper" },
                    { 3, "Computer Networks", 290, "Prof. Vint Cerf" },
                    { 4, "Software Engineering", 350, "Margaret Hamilton" },
                    { 5, "Machine Learning", 400, "Andrew Ng" },
                    { 6, "Mobile Development", 310, "Steve Jobs" },
                    { 7, "Cloud Computing", 380, "Jeff Bezos" },
                    { 8, "Cyber Security", 420, "Kevin Mitnick" },
                    { 9, "Artificial Intelligence", 450, "Yann LeCun" },
                    { 10, "DevOps Fundamentals", 340, "Gene Kim" }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "StudentId", "Average", "CourseId", "Name", "Password" },
                values: new object[,]
                {
                    { 1, 88.5, 1, "John Smith", "pass123" },
                    { 2, 92.3, 4, "Emma Johnson", "emma456" },
                    { 3, 85.7, 2, "Michael Brown", "mike789" },
                    { 4, 94.1, 9, "Sarah Davis", "sarah321" },
                    { 5, 79.8, 3, "David Wilson", "david654" },
                    { 6, 91.2, 5, "Lisa Martinez", "lisa987" },
                    { 7, 87.6, 6, "James Anderson", "james111" },
                    { 8, 90.4, 8, "Jennifer Taylor", "jenny222" },
                    { 9, 83.9, 7, "Robert Thomas", "rob333" },
                    { 10, 95.6, 4, "Maria Garcia", "maria444" },
                    { 11, 86.3, 10, "William Lee", "will555" },
                    { 12, 89.7, 2, "Jessica White", "jess666" },
                    { 13, 82.4, 1, "Christopher Hall", "chris777" },
                    { 14, 93.8, 5, "Amanda Clark", "amanda888" },
                    { 15, 88.1, 9, "Daniel Rodriguez", "dan999" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Students_CourseId",
                table: "Students",
                column: "CourseId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "Courses");
        }
    }
}
