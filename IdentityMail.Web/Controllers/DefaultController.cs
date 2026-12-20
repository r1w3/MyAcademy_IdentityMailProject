using IdentityMail.Web.Context;
using IdentityMail.Web.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMail.Web.Controllers
{
    public class DefaultController(UserManager<AppUser> _userManager,AppDbContext _context) : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> ListSentMessages(int id)
        {

            //BURADAN DEVAM ET

            var user = await _userManager.FindByNameAsync(User.Identity.Name);

                        

            var getMessages = await _context.UserMessages.Include(x => x.Sender).Include(x=>x.Receiver).Where(x => x.SenderId == user.Id).ToListAsync();

            return View(getMessages);
        }
    }
}
