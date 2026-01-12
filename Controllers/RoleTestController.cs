using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagement.Controllers
{
    public class RoleTestController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;

        public RoleTestController(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> MakeAdmin(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return Content("User not found");

            await _userManager.AddToRoleAsync(user, "Admin");
            return Content("Admin role assigned. LOG OUT AND LOG IN AGAIN.");
        }
    }
}
