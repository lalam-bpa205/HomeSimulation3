using HomeSimulation3.Areas.Admin.ViewModels.Employee;
using HomeSimulation3.DAL.Context;
using HomeSimulation3.Models;
using HomeSimulation3.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HomeSimulation3.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;
        public EmployeeController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Employee> employees = await _db.Employees
                .Include(e => e.Position)
                .ToListAsync();
            return View(employees);
        }
        public async Task<IActionResult> Create()
        {
            ViewBag.Positions = await _db.Positions.ToListAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateEmployeeVM employeeVM)
        {
            ViewBag.Positions = await _db.Positions.ToListAsync();
            if (employeeVM.ImageFile is null)
            {
                ModelState.AddModelError("ImageFile", "Image is required");
                return View();
            }
            if (!employeeVM.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "File must be an image");
                return View();
            }
            if (employeeVM.ImageFile.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("ImageFile", "Image can not exceed 2MB");
                return View();
            }

            if (!ModelState.IsValid) return View(employeeVM);
            Employee employee = new Employee()
            {
                Name = employeeVM.Name,
                FullAdress = employeeVM.FullAdress,
                PositionId = employeeVM.PositionId,
                ImageUrl = employeeVM.ImageFile.SaveImage(_env, "uploads/employees")
            };
            await _db.Employees.AddAsync(employee);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();
            Employee? employee = await _db.Employees.FindAsync(id);
            if (employee is null) return NotFound();
            employee.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int? id)
        {
            if (id is null) return NotFound();
            Employee? employee = await _db.Employees.FindAsync(id);
            if (employee is null) return NotFound();
            employee.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int? id)
        {
            ViewBag.Positions = await _db.Positions.ToListAsync();
            if (id is null) return NotFound();
            Employee? employee = await _db.Employees
                .Include(e => e.Position)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (employee is null) return NotFound();
            UpdateEmployeeVM employeeVM = new UpdateEmployeeVM()
            {
                Name = employee.Name,
                FullAdress = employee.FullAdress,
                PositionId = employee.PositionId,
                ImageUrl = employee.ImageUrl,
            };
            return View(employeeVM);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateEmployeeVM employeeVM)
        {
            ViewBag.Positions = await _db.Positions.ToListAsync();
            if (employeeVM.ImageFile is null)
            {
                ModelState.AddModelError("ImageFile", "Image is required");
                return View();
            }
            if (!employeeVM.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "File must be an image");
                return View();
            }
            if (employeeVM.ImageFile.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("ImageFile", "Image can not exceed 2MB");
                return View();
            }

            if (!ModelState.IsValid) return View(employeeVM);
            Employee? oldEmployee = await _db.Employees
                .Include(e => e.Position)
                .FirstOrDefaultAsync(e => e.Id == employeeVM.Id);
            if (oldEmployee is null) return NotFound();
            oldEmployee.Name = employeeVM.Name;
            oldEmployee.FullAdress = employeeVM.FullAdress;
            oldEmployee.PositionId = employeeVM.PositionId;
            if (employeeVM.ImageUrl != null)
            {
                oldEmployee.ImageUrl = employeeVM.ImageFile.SaveImage(_env, "uploads/employees");
            }
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));


        }
    }
}
