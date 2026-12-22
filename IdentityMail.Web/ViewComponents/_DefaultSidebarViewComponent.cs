using IdentityMail.Web.Context;
using IdentityMail.Web.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMail.Web.Components
{
    public class _DefaultSidebarViewComponent(UserManager<AppUser> _userManager,
                                              AppDbContext _context) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _userManager.FindByNameAsync(UserClaimsPrincipal.Identity.Name);

            ViewBag.unreadCount = await _context.UserMessages
                .CountAsync(x => x.ReceiverId == user.Id && !x.IsRead && !x.IsDeleted);
            ViewBag.userId = user.Id;
            return View();
        }
    }
}