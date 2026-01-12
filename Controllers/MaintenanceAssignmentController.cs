using AssetManagement.Data;
using AssetManagement.DataModel;
using AssetManagement.Hubs;
using AssetManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

using System.Security.Claims;

namespace AssetManagement.Controllers
{
    [Authorize] // 🔒 must be logged in
    public class MaintenanceAssignmentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly NotificationService _notificationService;
        private readonly IHubContext<NotificationHub> _hubContext;

        public MaintenanceAssignmentController(
            ApplicationDbContext context,
            NotificationService notificationService,
            IHubContext<NotificationHub> hubContext)
        {
            _context = context;
            _notificationService = notificationService;
            _hubContext = hubContext;
        }

        // =====================================================
        // ADMIN → ASSIGN MAINTENANCE ENGINEER (GET)
        // =====================================================
        [Authorize(Roles = "Admin")]
        public IActionResult Assign(Guid requestId)
        {
            ViewBag.RequestId = requestId;

            ViewData["EngineerId"] = new SelectList(
                _context.Employees
                    .Where(e => e.JobTitle == "Maintenance Engineer"),
                "EmployeeId",
                "FullName"
            );

            return View();
        }

        // =====================================================
        // ADMIN → ASSIGN MAINTENANCE ENGINEER (POST)
        // =====================================================
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Assign(Guid requestId, Guid engineerId)
        {
            var request = await _context.MaintenanceRequests.FindAsync(requestId);
            if (request == null)
                return NotFound();

            // prevent double assignment (IMPORTANT)
            bool alreadyAssigned = await _context.MaintenanceAssignments
                .AnyAsync(a => a.MaintenanceRequestId == requestId);

            if (alreadyAssigned)
            {
                TempData["Error"] = "This request is already assigned.";
                return RedirectToAction("Index", "MaintenanceRequest");
            }

            var assignment = new MaintenanceAssignment
            {
                MaintenanceAssignmentId = Guid.NewGuid(),
                MaintenanceRequestId = requestId,
                EngineerId = engineerId,
                AssignedDate = DateTime.Now
            };

            request.Status = "Assigned";

            _context.MaintenanceAssignments.Add(assignment);
            await _context.SaveChangesAsync();

            // 🔔 Notify Engineer
            await _notificationService.CreateNotification(
                "Maintenance request assigned to you",
                "Assignment",
                "Maintenance"
            );

            await _hubContext.Clients.All.SendAsync(
                "ReceiveMessage",
                "System",
                "Maintenance request assigned"
            );

            return RedirectToAction("Index", "MaintenanceRequest");
        }

        // =====================================================
        // MAINTENANCE ENGINEER → VIEW ASSIGNED TASKS
        // =====================================================
        [Authorize(Roles = "MaintenanceEngineer")]
        public async Task<IActionResult> MyTasks()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var engineer = await _context.Employees.FirstOrDefaultAsync(e => e.ApplicationUserId == userId);

            if (engineer == null)
            {
                return NotFound();
            }

            var tasks = await _context.MaintenanceAssignments
                .Include(a => a.MaintenanceRequest)
                    .ThenInclude(r => r.Asset)
                .Where(a => a.EngineerId == engineer.EmployeeId)
                .OrderByDescending(a => a.AssignedDate)
                .ToListAsync();

            return View(tasks);
        }
    }
}
