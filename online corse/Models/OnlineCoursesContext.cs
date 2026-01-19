using Microsoft.EntityFrameworkCore;

namespace online_corse.Models
{
    public class OnlineCoursesContext : DbContext
    {
        public OnlineCoursesContext(DbContextOptions<OnlineCoursesContext> options) : base(options)

        { }

        public DbSet<Student> Students { get; set; }

        public DbSet<Course> Courses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Course>().HasData(
                new Course { CourseId = 1, CourseName = "Data Structures", CoursePrice = 280, Instructor = "Dr. Alan Turing" },
                new Course { CourseId = 2, CourseName = "Database Systems", CoursePrice = 320, Instructor = "Dr. Grace Hopper" },
                new Course { CourseId = 3, CourseName = "Computer Networks", CoursePrice = 290, Instructor = "Prof. Vint Cerf" },
                new Course { CourseId = 4, CourseName = "Software Engineering", CoursePrice = 350, Instructor = "Margaret Hamilton" },
                new Course { CourseId = 5, CourseName = "Machine Learning", CoursePrice = 400, Instructor = "Andrew Ng" },
                new Course { CourseId = 6, CourseName = "Mobile Development", CoursePrice = 310, Instructor = "Steve Jobs" },
                new Course { CourseId = 7, CourseName = "Cloud Computing", CoursePrice = 380, Instructor = "Jeff Bezos" },
                new Course { CourseId = 8, CourseName = "Cyber Security", CoursePrice = 420, Instructor = "Kevin Mitnick" },
                new Course { CourseId = 9, CourseName = "Artificial Intelligence", CoursePrice = 450, Instructor = "Yann LeCun" },
                new Course { CourseId = 10, CourseName = "DevOps Fundamentals", CoursePrice = 340, Instructor = "Gene Kim" }
            );

            modelBuilder.Entity<Student>().HasData(
            new Student
            {
                StudentId = 1,
                Name = "John Smith",
                Average = 88.5,
                Password = "pass123",
                CourseId = 1
            },
            new Student
            {
                StudentId = 2,
                Name = "Emma Johnson",
                Average = 92.3,
                Password = "emma456",
                CourseId = 4
            },
            new Student
            {
                StudentId = 3,
                Name = "Michael Brown",
                Average = 85.7,
                Password = "mike789",
                CourseId = 2
            },
            new Student
            {
                StudentId = 4,
                Name = "Sarah Davis",
                Average = 94.1,
                Password = "sarah321",
                CourseId = 9
            },
            new Student
            {
                StudentId = 5,
                Name = "David Wilson",
                Average = 79.8,
                Password = "david654",
                CourseId = 3
            },
            new Student
            {
                StudentId = 6,
                Name = "Lisa Martinez",
                Average = 91.2,
                Password = "lisa987",
                CourseId = 5
            },
            new Student
            {
                StudentId = 7,
                Name = "James Anderson",
                Average = 87.6,
                Password = "james111",
                CourseId = 6
            },
            new Student
            {
                StudentId = 8,
                Name = "Jennifer Taylor",
                Average = 90.4,
                Password = "jenny222",
                CourseId = 8
            },
            new Student
            {
                StudentId = 9,
                Name = "Robert Thomas",
                Average = 83.9,
                Password = "rob333",
                CourseId = 7
            },
            new Student
            {
                StudentId = 10,
                Name = "Maria Garcia",
                Average = 95.6,
                Password = "maria444",
                CourseId = 4
            },
             new Student
             {
                 StudentId = 11,
                 Name = "William Lee",
                 Average = 86.3,
                 Password = "will555",
                 CourseId = 10
             },
             new Student
             {
                 StudentId = 12,
                 Name = "Jessica White",
                 Average = 89.7,
                 Password = "jess666",
                 CourseId = 2
             },
             new Student
             {
                 StudentId = 13,
                 Name = "Christopher Hall",
                 Average = 82.4,
                 Password = "chris777",
                 CourseId = 1
             },
             new Student
             {
                 StudentId = 14,
                 Name = "Amanda Clark",
                 Average = 93.8,
                 Password = "amanda888",
                 CourseId = 5
             },
             new Student
             {
                 StudentId = 15,
                 Name = "Daniel Rodriguez",
                 Average = 88.1,
                 Password = "dan999",
                 CourseId = 9
             }
        );
        }
    }
}

