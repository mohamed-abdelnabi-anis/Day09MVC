namespace Day02MVC.Models
{
    public class Teachers
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal Salary { get; set; }
        public string? Address { get; set; }

        public int CourseId { get; set; }
        public Courses Course { get; set; }

        public int DepartmentId { get; set; }
        public Departments Department { get; set; }
    }
}
