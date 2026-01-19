namespace online_corse.Models
{
    public class Student
    {
        public int StudentId { set; get; }
        public string Name { set; get; } = string.Empty;
        public double Average { set; get; }
        public string Password { set; get; } = string.Empty;
        public int CourseId { set; get; }
        public Course? Course { set; get; }
    }
}
