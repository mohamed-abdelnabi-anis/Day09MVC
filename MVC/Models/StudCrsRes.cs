namespace Day02MVC.Models
{
    public class StudCrsRes
    {
        public int StudentId { get; set; }
        public Students Student { get; set; }

        public int CourseId { get; set; }
        public Courses Course { get; set; }

        public int Grade { get; set; }
    }
}
