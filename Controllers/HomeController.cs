using System.Diagnostics;
using AssetManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagement.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AssetManagement.Data.ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, AssetManagement.Data.ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            ViewData["TotalAssets"] = _context.Assets.Count(a => a.IsActive);
            ViewData["TotalEmployees"] = _context.Employees.Count(e => e.IsActive);
            ViewData["TotalDepartments"] = _context.Departments.Count(d => d.IsActive);
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
