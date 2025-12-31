using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AssetManagement.Data;
using AssetManagement.DataModel;
using AssetManagement.Services;
using Microsoft.AspNetCore.SignalR;
using AssetManagement.Hubs;

namespace AssetManagement.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly NotificationService _notificationService;
        private readonly IHubContext<NotificationHub> _hubContext;

        public EmployeeController(ApplicationDbContext context, NotificationService notificationService, IHubContext<NotificationHub> hubContext)
        {
            _context = context;
            _notificationService = notificationService;
            _hubContext = hubContext;
        }

        // GET: Employee
        public async Task<IActionResult> Index()
        {
            var employees = _context.Employees.Include(e => e.Department);
            return View(await employees.ToListAsync());
        }

        // GET: Employee/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(m => m.EmployeeId == id.Value);
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // GET: Employee/Create
        public IActionResult Create()
        {
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "DepartmentId", "DepartmentName");
            return View();
        }

        // POST: Employee/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EmployeeId,FullName,Email,Phone,NID,Address,Birthdate,Gender,Age,DepartmentId,JobTitle,IsActive")] Employee employee)
        {
            if (ModelState.IsValid)
            {
                employee.EmployeeId = Guid.NewGuid();
                _context.Add(employee);
                await _context.SaveChangesAsync();
                await _notificationService.CreateNotification($"A new employee has been created: {employee.FullName}", "Create", "Employee");
                await _hubContext.Clients.All.SendAsync("ReceiveMessage", "System", $"A new employee has been created: {employee.FullName}");
                return RedirectToAction(nameof(Index));
            }
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "DepartmentId", "DepartmentName", employee.DepartmentId);
            return View(employee);
        }

        // GET: Employee/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "DepartmentId", "DepartmentName", employee.DepartmentId);
            return View(employee);
        }

        // POST: Employee/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("EmployeeId,FullName,Email,Phone,NID,Address,Birthdate,Gender,Age,DepartmentId,JobTitle,IsActive")] Employee employee)
        {
            if (id != employee.EmployeeId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(employee);
                    await _context.SaveChangesAsync();
                    await _notificationService.CreateNotification($"An employee has been updated: {employee.FullName}", "Update", "Employee");
                    await _hubContext.Clients.All.SendAsync("ReceiveMessage", "System", $"An employee has been updated: {employee.FullName}");
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmployeeExists(employee.EmployeeId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "DepartmentId", "DepartmentName", employee.DepartmentId);
            return View(employee);
        }

        // GET: Employee/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(m => m.EmployeeId == id.Value);
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // POST: Employee/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                // Assuming permanent delete is desired for employees since there is no soft delete logic here
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Index));
        }

        private bool EmployeeExists(Guid id)
        {
            return _context.Employees.Any(e => e.EmployeeId == id);
        }

        [AcceptVerbs("GET", "POST")]
        public IActionResult IsEmployeeIdUnique(Guid employeeId)
        {
            var isUnique = !_context.Employees.Any(e => e.EmployeeId == employeeId);
            return Json(isUnique);
        }

        [AcceptVerbs("GET", "POST")]
        public IActionResult IsEmailUnique(string email, Guid? employeeId)
        {
            if (employeeId.HasValue)
            {
                var isUnique = !_context.Employees.Any(e => e.Email == email && e.EmployeeId != employeeId.Value);
                return Json(isUnique);
            }
            else
            {
                var isUnique = !_context.Employees.Any(e => e.Email == email);
                return Json(isUnique);
            }
        }

        [AcceptVerbs("GET", "POST")]
        public IActionResult IsPhoneUnique(string phone, Guid? employeeId)
        {
            if (employeeId.HasValue)
            {
                var isUnique = !_context.Employees.Any(e => e.Phone == phone && e.EmployeeId != employeeId.Value);
                return Json(isUnique);
            }
            else
            {
                var isUnique = !_context.Employees.Any(e => e.Phone == phone);
                return Json(isUnique);
            }
        }

        [AcceptVerbs("GET", "POST")]
        public IActionResult IsNidUnique(string nid, Guid? employeeId)
        {
            if (employeeId.HasValue)
            {
                var isUnique = !_context.Employees.Any(e => e.NID == nid && e.EmployeeId != employeeId.Value);
                return Json(isUnique);
            }
            else
            {
                var isUnique = !_context.Employees.Any(e => e.NID == nid);
                return Json(isUnique);
            }
        }
    }
}
