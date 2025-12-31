using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
    public class DistributedAssetController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly NotificationService _notificationService;
        private readonly IHubContext<NotificationHub> _hubContext;

        public DistributedAssetController(ApplicationDbContext context, NotificationService notificationService, IHubContext<NotificationHub> hubContext)
        {
            _context = context;
            _notificationService = notificationService;
            _hubContext = hubContext;
        }

        // GET: DistributedAsset
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.DistributedAssets.Include(d => d.Asset).Include(d => d.Category).Include(d => d.Employee);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: DistributedAsset/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var distributedAsset = await _context.DistributedAssets
                .Include(d => d.Asset)
                .Include(d => d.Category)
                .Include(d => d.Employee)
                .FirstOrDefaultAsync(m => m.DistributedAssetId == id);
            if (distributedAsset == null)
            {
                return NotFound();
            }

            return View(distributedAsset);
        }

        // GET: DistributedAsset/Create
        public IActionResult Create()
        {
            ViewData["AssetId"] = new SelectList(_context.Assets, "AssetId", "Brand");
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName");
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "FullName");
            return View();
        }

        // POST: DistributedAsset/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DistributedAssetId,EmployeeId,CategoryId,AssetId,AssignedDate,EndDate,Notes")] DistributedAsset distributedAsset)
        {
            if (ModelState.IsValid)
            {
                distributedAsset.DistributedAssetId = Guid.NewGuid();
                _context.Add(distributedAsset);
                await _context.SaveChangesAsync();
                await _notificationService.CreateNotification($"A new asset has been distributed", "Create", "DistributedAsset");
                await _hubContext.Clients.All.SendAsync("ReceiveMessage", "System", $"A new asset has been distributed");
                return RedirectToAction(nameof(Index));
            }
            ViewData["AssetId"] = new SelectList(_context.Assets, "AssetId", "Brand", distributedAsset.AssetId);
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName", distributedAsset.CategoryId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "FullName", distributedAsset.EmployeeId);
            return View(distributedAsset);
        }

        // GET: DistributedAsset/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var distributedAsset = await _context.DistributedAssets.FindAsync(id);
            if (distributedAsset == null)
            {
                return NotFound();
            }
            ViewData["AssetId"] = new SelectList(_context.Assets, "AssetId", "Brand", distributedAsset.AssetId);
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName", distributedAsset.CategoryId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "FullName", distributedAsset.EmployeeId);
            return View(distributedAsset);
        }

        // POST: DistributedAsset/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("DistributedAssetId,EmployeeId,CategoryId,AssetId,AssignedDate,EndDate,Notes")] DistributedAsset distributedAsset)
        {
            if (id != distributedAsset.DistributedAssetId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(distributedAsset);
                    await _context.SaveChangesAsync();
                    await _notificationService.CreateNotification($"A distributed asset has been updated", "Update", "DistributedAsset");
                    await _hubContext.Clients.All.SendAsync("ReceiveMessage", "System", $"A distributed asset has been updated");
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DistributedAssetExists(distributedAsset.DistributedAssetId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            ViewData["AssetId"] = new SelectList(_context.Assets, "AssetId", "Brand", distributedAsset.AssetId);
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName", distributedAsset.CategoryId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "FullName", distributedAsset.EmployeeId);
            return View(distributedAsset);
        }

        // GET: DistributedAsset/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var distributedAsset = await _context.DistributedAssets
                .Include(d => d.Asset)
                .Include(d => d.Category)
                .Include(d => d.Employee)
                .FirstOrDefaultAsync(m => m.DistributedAssetId == id);
            if (distributedAsset == null)
            {
                return NotFound();
            }

            return View(distributedAsset);
        }

        // POST: DistributedAsset/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var distributedAsset = await _context.DistributedAssets.FindAsync(id);
            if (distributedAsset != null)
            {
                _context.DistributedAssets.Remove(distributedAsset);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Index));
        }

        private bool DistributedAssetExists(Guid id)
        {
            return _context.DistributedAssets.Any(e => e.DistributedAssetId == id);
        }
    }
}
