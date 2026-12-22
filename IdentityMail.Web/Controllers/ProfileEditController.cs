using IdentityMail.Web.Context;
using IdentityMail.Web.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMail.Web.Controllers
{
    public class ProfileEditController(UserManager<AppUser> _userManager) : Controller
    {
        public async Task<IActionResult> Index(int id)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == id);

            if (user==null)
            {
                return NotFound();
            }

            return View(user);

        }
        
    }
}
