using Day02MVC.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Day02MVC.ViewModels
{
    public class StudentDeptViewModel
    {
        
            public Students Student { get; set; }
            public IEnumerable<SelectListItem> Departments { get; set; }
        }
    }


