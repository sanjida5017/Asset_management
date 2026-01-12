using AssetManagement.Data;
using System.Security.Claims;
using AssetManagement.DataModel;
using AssetManagement.Hubs;
using AssetManagement.Models.Maintenance;
using AssetManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace AssetManagement.Controllers
{
    [Authorize(Roles = "MaintenanceEngineer")]
    public class MaintenanceReportController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly NotificationService _notificationService;
        private readonly IHubContext<NotificationHub> _hubContext;

        public MaintenanceReportController(
            ApplicationDbContext context,
            NotificationService notificationService,
            IHubContext<NotificationHub> hubContext)
        {
            _context = context;
            _notificationService = notificationService;
            _hubContext = hubContext;
        }

        // ============================
        // GET: My Reports (Engineer)
        // ============================
        public async Task<IActionResult> MyReports()
        {
            // Get logged-in engineer's ID from Identity
            var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);
            var engineer = await _context.Employees
                .FirstOrDefaultAsync(e => e.ApplicationUserId == userId);

            if (engineer == null) return NotFound();

            var reports = await _context.MaintenanceReports
                .Include(r => r.MaintenanceRequest)
                .ThenInclude(req => req.Asset)
                .Where(r => r.EngineerId == engineer.EmployeeId)
                .ToListAsync();

            return View(reports);
        }

        // ============================
        // GET: Create Report (Engineer)
        // ============================
        public IActionResult Create(Guid requestId)
        {
            var vm = new MaintenanceReportVM
            {
                MaintenanceRequestId = requestId
            };

            return View(vm);
        }

        // ============================
        // POST: Create Report (Engineer)
        // ============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MaintenanceReportVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            // 🔒 TEMP FIX: pick assigned engineer from assignment
            var engineerId = await _context.MaintenanceAssignments
                .Where(a => a.MaintenanceRequestId == vm.MaintenanceRequestId)
                .Select(a => a.EngineerId)
                .FirstOrDefaultAsync();

            if (engineerId == Guid.Empty)
            {
                ModelState.AddModelError("", "Engineer not assigned.");
                return View(vm);
            }

            var report = new MaintenanceReport
            {
                MaintenanceReportId = Guid.NewGuid(),
                MaintenanceRequestId = vm.MaintenanceRequestId,
                EngineerId = engineerId,
                WorkDone = vm.WorkDone,
                Cost = 0
            };

            _context.MaintenanceReports.Add(report);

            var request = await _context.MaintenanceRequests
                .FindAsync(vm.MaintenanceRequestId);

            request!.Status = "Completed";

            await _context.SaveChangesAsync();

            // 🔔 Notification
            await _notificationService.CreateNotification(
                "Maintenance report submitted by engineer",
                "Update",
                "MaintenanceReport"
            );

            await _hubContext.Clients.All.SendAsync(
                "ReceiveMessage",
                "System",
                "Maintenance report submitted"
            );

            return RedirectToAction("Index", "MaintenanceRequest");
        }
    }
}
