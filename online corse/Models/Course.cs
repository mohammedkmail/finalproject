namespace online_corse.Models
{
    public class Course
    {
        public int CourseId { set; get; }
        public string CourseName { set; get; } = string.Empty;
        public int CoursePrice { set; get; }
        public string Instructor { set; get; } = string.Empty;
    }
}
