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

using Microsoft.AspNetCore.Authorization;

namespace AssetManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class QRCodeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly NotificationService _notificationService;
        private readonly IHubContext<NotificationHub> _hubContext;

        public QRCodeController(ApplicationDbContext context, NotificationService notificationService, IHubContext<NotificationHub> hubContext)
        {
            _context = context;
            _notificationService = notificationService;
            _hubContext = hubContext;
        }

        // GET: QRCode
        public async Task<IActionResult> Index()
        {
            var qRCodes = _context.QRCodes.Include(q => q.Asset);
            return View(await qRCodes.ToListAsync());
        }

        // GET: QRCode/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var qRCode = await _context.QRCodes
                .FirstOrDefaultAsync(m => m.QRCodeId == id);
            if (qRCode == null)
            {
                return NotFound();
            }

            return View(qRCode);
        }

        // GET: QRCode/Create
        public IActionResult Create()
        {
            var assets = _context.Assets
                .Where(a => a.IsActive)
                .Select(a => new
                {
                    a.AssetId,
                    DisplayName = $"{a.Brand} / {a.Model}"
                })
                .ToList();
            ViewBag.Assets = new SelectList(assets, "AssetId", "DisplayName");
            return View();
        }

        // POST: QRCode/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("QRCodeId,AssetId,QRCodeValue,GeneratedAt,IsPrinted,Notes")] QRCode qRCode)
        {
            if (ModelState.IsValid)
            {
                qRCode.QRCodeId = Guid.NewGuid();
                _context.Add(qRCode);
                await _context.SaveChangesAsync();
                await _notificationService.CreateNotification($"A new QR Code has been created", "Create", "QRCode");
                await _hubContext.Clients.All.SendAsync("ReceiveMessage", "System", $"A new QR Code has been created");
                return RedirectToAction(nameof(Index));
            }
            return View(qRCode);
        }

        // GET: QRCode/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var qRCode = await _context.QRCodes.FindAsync(id);
            if (qRCode == null)
            {
                return NotFound();
            }
            return View(qRCode);
        }

        // POST: QRCode/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("QRCodeId,AssetId,QRCodeValue,GeneratedAt,IsPrinted,Notes")] QRCode qRCode)
        {
            if (id != qRCode.QRCodeId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(qRCode);
                    await _context.SaveChangesAsync();
                    await _notificationService.CreateNotification($"A QR Code has been updated", "Update", "QRCode");
                    await _hubContext.Clients.All.SendAsync("ReceiveMessage", "System", $"A QR Code has been updated");
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!QRCodeExists(qRCode.QRCodeId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(qRCode);
        }

        // GET: QRCode/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var qRCode = await _context.QRCodes
                .FirstOrDefaultAsync(m => m.QRCodeId == id);
            if (qRCode == null)
            {
                return NotFound();
            }

            return View(qRCode);
        }

        // POST: QRCode/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var qRCode = await _context.QRCodes.FindAsync(id);
            if (qRCode != null)
            {
                _context.QRCodes.Remove(qRCode);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Index));
        }

        private bool QRCodeExists(Guid id)
        {
            return _context.QRCodes.Any(e => e.QRCodeId == id);
        }
    }
}
