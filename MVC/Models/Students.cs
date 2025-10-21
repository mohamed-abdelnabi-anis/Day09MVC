//namespace Day02MVC.Models
//{
//    public class Students
//    {
//        public int Id { get; set; }
//        public string? Name { get; set; }
//        public int Age { get; set; }

//        public int DepartmentId { get; set; }
//        public Departments Department { get; set; }

//        public ICollection<StudCrsRes> StudCrsRes { get; set; } = new List<StudCrsRes>();
//    }
//}

using System.ComponentModel.DataAnnotations;

namespace Day02MVC.Models
{
    public class Students
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم الطالب مطلوب")]
        [StringLength(100, ErrorMessage = "الاسم لا يمكن أن يتجاوز 100 حرف")]
        public string? Name { get; set; }

        [Range(16, 100, ErrorMessage = "العمر يجب أن يكون بين 16 و 100")]
        public int Age { get; set; }

        [Required(ErrorMessage = "يجب اختيار القسم")]
        public int DepartmentId { get; set; }

        public Departments Department { get; set; }

        public ICollection<StudCrsRes> StudCrsRes { get; set; } = new List<StudCrsRes>();
    }
}