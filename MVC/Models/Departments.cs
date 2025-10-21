namespace Day02MVC.Models
{
    public class Departments
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? MgrName { get; set; }

        public ICollection<Students> Students { get; set; } = new List<Students>();
        public ICollection<Teachers> Teachers { get; set; } = new List<Teachers>();
        public ICollection<Courses> Courses { get; set; } = new List<Courses>();
    }
}
