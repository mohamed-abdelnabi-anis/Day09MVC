
using Day02MVC.DbContexts;
using Day02MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Day02MVC.Controllers
{
    public class StudentController : Controller
    {
        private readonly Academy1DbContext _context;

        public StudentController()
        {
            _context = new Academy1DbContext();
        }

        public IActionResult Index(string search, int? departmentId, int page = 1, int pageSize = 5)
        {
            var query = _context.Students.Include(s => s.Department).AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(s => s.Name.Contains(search));

            if (departmentId.HasValue && departmentId > 0)
                query = query.Where(s => s.DepartmentId == departmentId.Value);

            var totalStudents = query.Count();
            var students = query
                            .Skip((page - 1) * pageSize)
                            .Take(pageSize)
                            .ToList();

            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name");
            ViewBag.CurrentSearch = search;
            ViewBag.CurrentDepartment = departmentId;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalStudents / (double)pageSize);

            return View(students);
        }

       
        public IActionResult Details(int id)
        {
            var student = _context.Students.Include(s => s.Department).FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound();

            return View(student);
        }

        
        public IActionResult Create()
        {
            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name");
            return View();
        }

      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Students student)
        {
            if (ModelState.IsValid)
            {
                _context.Students.Add(student);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name", student.DepartmentId);
            return View(student);
        }


        //public IActionResult Edit(int id)
        //{
        //    var student = _context.Students.Find(id);
        //    if (student == null) return NotFound();

        //    ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name", student.DepartmentId);
        //    return View(student);
        //}


        //[HttpPost]
        //public IActionResult Edit(Students student)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        _context.Students.Update(student);
        //        _context.SaveChanges();
        //        return RedirectToAction(nameof(Index));
        //    }

        //    ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name", student.DepartmentId);
        //    return View(student);
        //}


        // GET: Student/Edit/7
        //public IActionResult Edit(int id)
        //{
        //    var student = _context.Students.FirstOrDefault(s => s.Id == id);
        //    if (student == null)
        //        return NotFound();

        //    ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name", student.DepartmentId);
        //    return View(student);
        //}


        //// POST: Student/Edit
        //[HttpPost]
        //[IgnoreAntiforgeryToken]

        //    public IActionResult Edit( Students student)
        //{
        //    Console.WriteLine("====== ENTERED POST EDIT ======"); // السطر اللي هنضيفه

        //    if (!ModelState.IsValid)
        //    {
        //        ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name", student.DepartmentId);
        //        return View(student);
        //    }

        //    // نتأكد إن السطر موجود قبل التعديل
        //    var existing = _context.Students.FirstOrDefault(s => s.Id == student.Id);
        //    if (existing == null)
        //        return NotFound();

        //    // نحدّث البيانات يدويًا
        //    existing.Name = student.Name;
        //    existing.Age = student.Age;
        //    existing.DepartmentId = student.DepartmentId;

        //    _context.SaveChanges();

        //    // بعد التعديل نرجع لقائمة الطلاب
        //    return RedirectToAction("Index");
        //}


        //public IActionResult Delete(int id)
        //{
        //    var student = _context.Students.Include(s => s.Department).FirstOrDefault(s => s.Id == id);
        //    if (student == null) return NotFound();

        //    return View(student);
        //}

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);

            if (student == null)
                return NotFound();

            ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name", student.Department);

            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Students student)
        {
            if (id != student.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(student);
                    _context.SaveChanges();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Students.Any(s => s.Id == student.Id))
                        return NotFound();
                    else
                        throw;
                }
            }

            ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name", student.DepartmentId);
            return View(student);
        }


        [HttpPost, ActionName("Delete")]
        
        public IActionResult DeleteConfirmed(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null) return NotFound();

            _context.Students.Remove(student);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}