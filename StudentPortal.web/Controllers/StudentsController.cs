using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPortal.web.Data;
using StudentPortal.web.Models;
using StudentPortal.web.Models.Entities;
using System.Linq;

namespace StudentPortal.web.Controllers
{
    public class StudentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 🔹 ACCESS DENIED PAGE (inside controller)
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        // 🔹 VIEW FOR ALL ROLES
        [Authorize(Roles = "Admin,Teacher,Student")]
        public IActionResult Index()
        {
            var students = _context.Students.ToList();
            return View(students);
        }

        // 🔹 ADD — Admin + Teacher only
        [Authorize(Roles = "Admin,Teacher")]
        public IActionResult Add()
        {
            return View();
        }

        [Authorize(Roles = "Admin,Teacher")]
        [HttpPost]
        public IActionResult Add(AddStudentViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return View(viewModel);

            var student = new Student
            {
                Id = Guid.NewGuid(),
                Name = viewModel.Name,
                School = viewModel.School,
                Gender = viewModel.Gender,
                BirthDate = viewModel.BirthDate,
                Progress = viewModel.Progress
            };

            _context.Students.Add(student);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // 🔹 EDIT — Admin + Teacher
        [Authorize(Roles = "Admin,Teacher")]
        public IActionResult Edit(Guid id)
        {
            var student = _context.Students.Find(id);
            if (student == null) return NotFound();

            var viewModel = new AddStudentViewModel
            {
                Id = student.Id,
                Name = student.Name,
                School = student.School,
                Gender = student.Gender,
                BirthDate = student.BirthDate,
                Progress = student.Progress
            };

            return View(viewModel);
        }

        [Authorize(Roles = "Admin,Teacher")]
        [HttpPost]
        public IActionResult Edit(AddStudentViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return View(viewModel);

            var student = _context.Students.Find(viewModel.Id);
            if (student == null) return NotFound();

            student.Name = viewModel.Name;
            student.School = viewModel.School;
            student.Gender = viewModel.Gender;
            student.BirthDate = viewModel.BirthDate;
            student.Progress = viewModel.Progress;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // 🔹 DELETE — Admin only
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var student = _context.Students.Find(id);
            if (student == null) return NotFound();

            _context.Students.Remove(student);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
