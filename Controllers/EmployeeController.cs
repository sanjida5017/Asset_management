using AssetManagement.Data;
using AssetManagement.DataModel;
using AssetManagement.Hubs;
using AssetManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AssetManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly NotificationService _notificationService;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly UserManager<IdentityUser> _userManager;

        public EmployeeController(
            ApplicationDbContext context,
            NotificationService notificationService,
            IHubContext<NotificationHub> hubContext,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _notificationService = notificationService;
            _hubContext = hubContext;
            _userManager = userManager;
        }

        // =========================
        // LIST
        // =========================
        public async Task<IActionResult> Index()
        {
            return View(await _context.Employees.Include(e => e.Department).ToListAsync());
        }

        // =========================
        // CREATE
        // =========================
        public IActionResult Create()
        {
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "DepartmentId", "DepartmentName");
            ViewData["Users"] = new SelectList(_userManager.Users, "Id", "Email");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee, string selectedUserId)
        {
            if (!ModelState.IsValid)
            {
                ViewData["DepartmentId"] = new SelectList(_context.Departments, "DepartmentId", "DepartmentName");
                ViewData["Users"] = new SelectList(_userManager.Users, "Id", "Email");
                return View(employee);
            }

            var user = await _userManager.FindByIdAsync(selectedUserId);
            if (user == null)
            {
                ModelState.AddModelError("", "Selected user not found.");
                return View(employee);
            }

            employee.EmployeeId = Guid.NewGuid();
            employee.ApplicationUserId = user.Id;

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            // ROLE ASSIGNMENT
            if (employee.JobTitle == "Maintenance Engineer")
                await _userManager.AddToRoleAsync(user, "MaintenanceEngineer");
            else
                await _userManager.AddToRoleAsync(user, "Employee");

            await _notificationService.CreateNotification(
                $"Employee created: {employee.FullName}",
                "Create",
                "Employee"
            );

            return RedirectToAction(nameof(Index));
        }

        // =========================
        // EMPLOYEE / ENGINEER PROFILE
        // =========================
        [Authorize(Roles = "Employee,MaintenanceEngineer")]
        public async Task<IActionResult> MyProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var employee = await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.ApplicationUserId == userId);

            if (employee == null)
                return NotFound();

            return View(employee);
        }
    }
}
