namespace Day02MVC.Models
{
    public class Courses
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Degree { get; set; }
        public int MinDegree { get; set; }

        public int DepartmentId { get; set; }
        public Departments Department { get; set; }

        public ICollection<Teachers> Teachers { get; set; } = new List<Teachers>();
        public ICollection<StudCrsRes> StudCrsRes { get; set; } = new List<StudCrsRes>();
    }
}
