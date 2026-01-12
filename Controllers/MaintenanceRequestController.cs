using AssetManagement.Data;
using AssetManagement.DataModel;
using AssetManagement.Models.Maintenance;
using AssetManagement.Services;
using AssetManagement.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AssetManagement.Controllers
{
    [Authorize] // 🔒 user must be logged in
    public class MaintenanceRequestController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly NotificationService _notificationService;
        private readonly IHubContext<NotificationHub> _hubContext;

        public MaintenanceRequestController(
            ApplicationDbContext context,
            NotificationService notificationService,
            IHubContext<NotificationHub> hubContext)
        {
            _context = context;
            _notificationService = notificationService;
            _hubContext = hubContext;
        }

        // =====================================================
        // EMPLOYEE → CREATE MAINTENANCE REQUEST
        // =====================================================
        [Authorize(Roles = "Employee")]
        public IActionResult Create()
        {
            ViewData["AssetId"] = new SelectList(_context.Assets, "AssetId", "Brand");
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Employee")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MaintenanceRequestVM vm)
        {
            if (!ModelState.IsValid)
            {
                ViewData["AssetId"] = new SelectList(_context.Assets, "AssetId", "Brand");
                return View(vm);
            }

            // 🔗 Get logged-in user's EmployeeId
            var employeeId = Guid.Parse(
                User.FindFirstValue("EmployeeId")!
            );

            var request = new MaintenanceRequest
            {
                MaintenanceRequestId = Guid.NewGuid(),
                AssetId = vm.AssetId,
                RequestedByEmployeeId = employeeId,
                IssueDescription = vm.IssueDescription,
                Status = "Open",
                CreatedAt = DateTime.Now
            };

            _context.MaintenanceRequests.Add(request);
            await _context.SaveChangesAsync();

            await _notificationService.CreateNotification(
                "New maintenance request submitted",
                "Create",
                "MaintenanceRequest"
            );

            await _hubContext.Clients.All.SendAsync(
                "ReceiveMessage",
                "System",
                "New maintenance request submitted"
            );

            return RedirectToAction(nameof(MyRequests));
        }

        // =====================================================
        // EMPLOYEE → VIEW OWN REQUESTS ONLY
        // =====================================================
        [Authorize(Roles = "Employee")]
        [HttpGet]
        public async Task<IActionResult> MyRequests()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.ApplicationUserId == userId);

            if (employee == null)
            {
                return NotFound();
            }

            var data = await _context.MaintenanceRequests
                .Include(r => r.Asset)
                .Where(r => r.RequestedByEmployeeId == employee.EmployeeId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(data);
        }

        // =====================================================
        // ADMIN → VIEW ALL REQUESTS
        // =====================================================
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var data = await _context.MaintenanceRequests
                .Include(r => r.Asset)
                .Include(r => r.RequestedByEmployee)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(data);
        }
    }
}
