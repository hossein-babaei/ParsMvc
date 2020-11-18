using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PMVC.Data;
using System.Security.Claims;
using System.Threading.Tasks;

namespace PMVC.Components
{
    public class ProfileSidebar : ViewComponent
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ProfileSidebar(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _userManager.FindByIdAsync(HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier));
            ViewData["name"] = user.Firstname + " " + user.Lastname;
            ViewData["avatar"] = user.Avatar;
            return View("View");
        }
    }
}