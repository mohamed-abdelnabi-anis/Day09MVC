using Day02MVC.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Day02MVC.ViewModels
{
    public class DeptWithExtraInfoViewModel
    {
        public string DepartmentName { get; set; }
        public List<SelectListItem> StudentsOver25 { get; set; } = new();
        public string DepartmentState { get; set; }

        public static DeptWithExtraInfoViewModel FromDepartment(Departments dept)
        {
            var studentsOver25 = dept.Students?
                .Where(s => s.Age > 25)
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.Name
                })
                .ToList() ?? new List<SelectListItem>();

            var state = (dept.Students?.Count() ?? 0) > 50 ? "Main" : "Branch";

            return new DeptWithExtraInfoViewModel
            {
                DepartmentName = dept.Name,
                StudentsOver25 = studentsOver25,
                DepartmentState = state
            };
        }
    }
}

