using IdentityMail.Web.Context;
using IdentityMail.Web.DTOs.UserDtos;
using IdentityMail.Web.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMail.Web.Controllers
{


    [Authorize(Roles = "Admin")]
    public class AdminController(UserManager<AppUser> _userManager, AppDbContext _context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            ViewBag.Name = user.FirstName;
            return View();
        }

        
        public async Task<IActionResult> ListUser()
        {
            var users = await _userManager.Users.ToListAsync();
            var list = new List<UserListDto>();


            foreach(var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                list.Add(new UserListDto
                {
                    Id = user.Id,
                    FullName = user.FirstName + " " + user.LastName,
                    Email = user.Email,
                    Roles = roles.Any() ? string.Join(",", roles) : "-"
                });
            }

            return View(list);
        }

        public async Task<IActionResult> Stats()
        {
            var last24 = DateTime.Now.AddHours(-24);

            ViewBag.activeUsers = await _context.Users.CountAsync(x => x.isActive);
            ViewBag.passiveUsers = await _context.Users.CountAsync(x => !x.isActive);
            ViewBag.readMessages = await _context.UserMessages.CountAsync(x => x.IsRead && !x.IsDeleted);
            ViewBag.unreadMessages = await _context.UserMessages.CountAsync(x => !x.IsRead && !x.IsDeleted);
            ViewBag.deletedMessages = await _context.UserMessages.CountAsync(x => x.IsDeleted);
            ViewBag.last24hours = await _context.UserMessages.CountAsync(x => x.SendDate >= last24);
            ViewBag.userCount = await _context.Users.CountAsync();
            ViewBag.userMessageCount = await _context.UserMessages.CountAsync();

            // Son 7 günün mesaj sayıları
            var days = new List<string>();
            var dayCounts = new List<int>();
            for (int i = 6; i >= 0; i--)
            {
                var day = DateTime.Today.AddDays(-i);
                days.Add(day.ToString("dd MMM"));
                dayCounts.Add(await _context.UserMessages
                    .CountAsync(x => x.SendDate >= day && x.SendDate < day.AddDays(1)));
            }
            ViewBag.days = days;
            ViewBag.dayCounts = dayCounts;

            return View();
        }

        public async Task<IActionResult> Reports()
        {

           

           

            return View();
        }
        
    }
}
