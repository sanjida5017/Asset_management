using AssetManagement.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace AssetManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["TotalAssets"] = await _context.Assets.CountAsync(a => a.IsActive);
            ViewData["TotalEmployees"] = await _context.Employees.CountAsync(e => e.IsActive);
            ViewData["TotalDepartments"] = await _context.Departments.CountAsync(d => d.IsActive);
            ViewData["TotalDistributedAssets"] = await _context.DistributedAssets.CountAsync(d => d.IsActive);
            
            return View();
        }
    }
}