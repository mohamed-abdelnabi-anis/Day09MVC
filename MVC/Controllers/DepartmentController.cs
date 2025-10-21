using Day02MVC.DbContexts;
using Day02MVC.Models;
using Day02MVC.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace Day02MVC.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly Academy1DbContext _context = new Academy1DbContext();

        public IActionResult ShowAll()
        {
            var departments = _context.Departments
                                      .Include(d => d.Students)
                                      .ToList();
            return View(departments);
        }

        public IActionResult ShowDetails(int id)
        {
            var dept = _context.Departments
                               .Include(d => d.Students)
                               .FirstOrDefault(d => d.Id == id);

            if (dept == null) return NotFound();

            return View(dept);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Departments model)
        {
            if (!ModelState.IsValid) return View(model);

            _context.Departments.Add(model);
            _context.SaveChanges();
            return RedirectToAction(nameof(ShowAll));
        }

        public IActionResult DepartmentDetailsVM(int id)
        {
            var dept = _context.Departments
                               .Include(d => d.Students)
                               .FirstOrDefault(d => d.Id == id);

            if (dept == null) return NotFound();

            var vm = DeptWithExtraInfoViewModel.FromDepartment(dept);
            return View(vm);
        }
    }

}
