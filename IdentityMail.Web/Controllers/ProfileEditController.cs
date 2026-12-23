using IdentityMail.Web.Context;
using IdentityMail.Web.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMail.Web.Controllers
{
    [Authorize]
    public class ProfileEditController(UserManager<AppUser> _userManager) : Controller
    {
        public async Task<IActionResult> Index(int id)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);

            if (user.Id!=id)
            {
                return NotFound();
            }

            return View(user);

        }
        
    }
}
