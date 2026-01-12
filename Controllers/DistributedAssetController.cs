using System;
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

using Microsoft.AspNetCore.Authorization;

namespace AssetManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DistributedAssetController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly NotificationService _notificationService;
        private readonly IHubContext<NotificationHub> _hubContext;

        public DistributedAssetController(
            ApplicationDbContext context,
            NotificationService notificationService,
            IHubContext<NotificationHub> hubContext)
        {
            _context = context;
            _notificationService = notificationService;
            _hubContext = hubContext;
        }

        // ========================= INDEX =========================
        public async Task<IActionResult> Index()
        {
            var data = await _context.DistributedAssets
                .Include(d => d.Employee)
                .Include(d => d.Category)
                .Include(d => d.Asset)
                .ToListAsync();

            return View(data);
        }

        // ========================= DETAILS (FIXES 404) =========================
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
                return NotFound();

            var distributedAsset = await _context.DistributedAssets
                .Include(d => d.Employee)
                .Include(d => d.Category)
                .Include(d => d.Asset)
                .FirstOrDefaultAsync(d => d.DistributedAssetId == id);

            if (distributedAsset == null)
                return NotFound();

            return View(distributedAsset);
        }

        // ========================= CREATE (GET) =========================
        public IActionResult Create()
        {
            LoadDropdowns();
            return View(new DistributedAsset
            {
                AssignedDate = DateTime.Today
            });
        }

        // ========================= CREATE (POST) =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DistributedAsset distributedAsset)
        {
            if (!ModelState.IsValid)
            {
                LoadDropdowns();
                return View(distributedAsset);
            }

            // Prevent duplicate assignment
            bool alreadyAssigned = await _context.DistributedAssets
                .AnyAsync(d => d.AssetId == distributedAsset.AssetId && d.IsActive);

            if (alreadyAssigned)
            {
                ModelState.AddModelError("", "This asset is already assigned.");
                LoadDropdowns();
                return View(distributedAsset);
            }

            distributedAsset.DistributedAssetId = Guid.NewGuid();
            distributedAsset.Status = "Assigned";
            distributedAsset.IsActive = true;

            var asset = await _context.Assets.FindAsync(distributedAsset.AssetId);
            if (asset != null)
                asset.Status = "Assigned";

            _context.DistributedAssets.Add(distributedAsset);
            await _context.SaveChangesAsync();

            await _notificationService.CreateNotification(
                "A new asset has been assigned",
                "Create",
                "DistributedAsset");

            await _hubContext.Clients.All.SendAsync(
                "ReceiveMessage",
                "System",
                "A new asset has been assigned");

            return RedirectToAction(nameof(Index));
        }

        // ========================= EDIT (GET) =========================
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
                return NotFound();

            var distributedAsset = await _context.DistributedAssets.FindAsync(id);
            if (distributedAsset == null)
                return NotFound();

            LoadDropdowns(distributedAsset);
            return View(distributedAsset);
        }

        // ========================= EDIT (POST) =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, DistributedAsset model)
        {
            if (id != model.DistributedAssetId)
                return NotFound();

            if (!ModelState.IsValid)
            {
                LoadDropdowns(model);
                return View(model);
            }

            var existing = await _context.DistributedAssets
                .Include(d => d.Asset)
                .FirstOrDefaultAsync(d => d.DistributedAssetId == id);

            if (existing == null)
                return NotFound();

            // HANDOVER LOGIC
            if (existing.EmployeeId != model.EmployeeId)
            {
                existing.EndDate = DateTime.Today;
                existing.Status = "Transferred";
                existing.IsActive = false;

                var newAssignment = new DistributedAsset
                {
                    DistributedAssetId = Guid.NewGuid(),
                    AssetId = existing.AssetId,
                    CategoryId = model.CategoryId,
                    EmployeeId = model.EmployeeId,
                    AssignedDate = DateTime.Today,
                    Status = "Assigned",
                    IsActive = true,
                    Notes = "Transferred from previous employee"
                };

                _context.DistributedAssets.Add(newAssignment);
            }
            else
            {
                existing.Notes = model.Notes;
            }

            await _context.SaveChangesAsync();

            await _notificationService.CreateNotification(
                "A distributed asset has been updated",
                "Update",
                "DistributedAsset");

            await _hubContext.Clients.All.SendAsync(
                "ReceiveMessage",
                "System",
                "A distributed asset has been updated");

            return RedirectToAction(nameof(Index));
        }

        // ========================= DELETE (RETURN ASSET) =========================
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
                return NotFound();

            var distributedAsset = await _context.DistributedAssets
                .Include(d => d.Employee)
                .Include(d => d.Category)
                .Include(d => d.Asset)
                .FirstOrDefaultAsync(d => d.DistributedAssetId == id);

            if (distributedAsset == null)
                return NotFound();

            return View(distributedAsset);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var distributedAsset = await _context.DistributedAssets
                .Include(d => d.Asset)
                .FirstOrDefaultAsync(d => d.DistributedAssetId == id);

            if (distributedAsset == null)
                return RedirectToAction(nameof(Index));

            distributedAsset.EndDate = DateTime.Today;
            distributedAsset.Status = "Returned";
            distributedAsset.IsActive = false;

            if (distributedAsset.Asset != null)
                distributedAsset.Asset.Status = "Available";

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ========================= HELPERS =========================
        private void LoadDropdowns(DistributedAsset? model = null)
        {
            ViewData["EmployeeId"] = new SelectList(
                _context.Employees.Where(e => e.IsActive),
                "EmployeeId",
                "FullName",
                model?.EmployeeId);

            ViewData["CategoryId"] = new SelectList(
                _context.Categories.Where(c => c.IsActive),
                "CategoryId",
                "CategoryName",
                model?.CategoryId);

            ViewData["AssetId"] = new SelectList(
                _context.Assets.Where(a => a.IsActive),
                "AssetId",
                "Brand",
                model?.AssetId);
        }
    }
}
