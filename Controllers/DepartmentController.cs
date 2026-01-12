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
    [Authorize(Roles = "Admin")]
    public class DepartmentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly NotificationService _notificationService;
        private readonly IHubContext<NotificationHub> _hubContext;

        public DepartmentController(ApplicationDbContext context, NotificationService notificationService, IHubContext<NotificationHub> hubContext)
        {
            _context = context;
            _notificationService = notificationService;
            _hubContext = hubContext;
        }

        // GET: Department
        public async Task<IActionResult> Index()
        {
            return View(await _context.Departments.ToListAsync());
        }

        // GET: Department/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null || id == Guid.Empty)
            {
                return NotFound();
            }

            var department = await _context.Departments
                .FirstOrDefaultAsync(m => m.DepartmentId == id.Value);
            if (department == null || !department.IsActive)
            {
                return NotFound();
            }

            return View(department);
        }

        // GET: Department/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Department/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DepartmentName,DepartmentCode,Description,IsActive,CreationDate")] Department department)
        {
            if (ModelState.IsValid)
            {
                if (department.CreationDate.HasValue)
                {
                    department.CreationDate = department.CreationDate.Value.ToUniversalTime();
                }
                _context.Add(department);
                await _context.SaveChangesAsync();
                await _notificationService.CreateNotification($"A new department has been created: {department.DepartmentName}", "Create", "Department");
                await _hubContext.Clients.All.SendAsync("ReceiveMessage", "System", $"A new department has been created: {department.DepartmentName}");
                return RedirectToAction(nameof(Index));
            }
            return View(department);
        }

        // GET: Department/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null || id == Guid.Empty)
            {
                return NotFound();
            }

            var department = await _context.Departments.FindAsync(id.Value);
            if (department == null || !department.IsActive)
            {
                return NotFound();
            }
            return View(department);
        }

        // POST: Department/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("DepartmentId,DepartmentName,DepartmentCode,Description,IsActive,CreationDate")] Department department)
        {
            if (id != department.DepartmentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (department.CreationDate.HasValue)
                    {
                        department.CreationDate = department.CreationDate.Value.ToUniversalTime();
                    }
                    _context.Update(department);
                    await _context.SaveChangesAsync();
                    await _notificationService.CreateNotification($"A department has been updated: {department.DepartmentName}", "Update", "Department");
                    await _hubContext.Clients.All.SendAsync("ReceiveMessage", "System", $"A department has been updated: {department.DepartmentName}");
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DepartmentExists(department.DepartmentId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(department);
        }

        // GET: Department/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null || id == Guid.Empty)
            {
                return NotFound();
            }

            var department = await _context.Departments
                .FirstOrDefaultAsync(m => m.DepartmentId == id.Value);
            if (department == null)
            {
                return NotFound();
            }

            return View(department);
        }

        // POST: Department/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department != null)
            {
                department.IsActive = false; // Soft delete
                _context.Update(department);
                await _context.SaveChangesAsync();
                await _notificationService.CreateNotification($"A department has been deleted (soft delete): {department.DepartmentName}", "Delete", "Department");
                await _hubContext.Clients.All.SendAsync("ReceiveMessage", "System", $"A department has been deleted (soft delete): {department.DepartmentName}");
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Index));
        }

        private bool DepartmentExists(Guid id)
        {
            return _context.Departments.Any(e => e.DepartmentId == id && e.IsActive);
        }

        // POST: Department/HardDelete/5 - Optional: for permanent removal
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HardDelete(Guid id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department != null)
            {
                _context.Departments.Remove(department);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
