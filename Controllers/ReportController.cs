using AssetManagement.Data;
using AssetManagement.Models.Reports;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssetManagement.Controllers
{
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> AssetDistribution(int? month, int? year)
        {
            var query = _context.DistributedAssets
                .Include(d => d.Asset)
                .Include(d => d.Category)
                .Include(d => d.Employee)
                .AsQueryable();

            if (month.HasValue)
                query = query.Where(d => d.AssignedDate.Month == month.Value);

            if (year.HasValue)
                query = query.Where(d => d.AssignedDate.Year == year.Value);

            var data = await query.ToListAsync();

            var vm = new AssetDistributionReportVM
            {
                TotalAssets = _context.Assets.Count(),
                TotalEmployees = _context.Employees.Count(),
                AssignedAssets = data.Count(d => d.EndDate == null),
                ReturnedAssets = data.Count(d => d.EndDate != null),

                Rows = data.Select(d => new AssetDistributionRow
                {
                    Asset = $"{d.Asset!.Brand} / {d.Asset.Model}",
                    Category = d.Category!.CategoryName,
                    Employee = d.Employee!.FullName,
                    AssignedDate = d.AssignedDate,
                    Status = d.EndDate == null ? "Assigned" : "Returned"
                }).ToList()
            };

            return View(vm);
        }
    }
}