using Microsoft.AspNetCore.Mvc;

namespace AssetManagement.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
