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
            ViewBag.Name = "Emir";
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

            ViewBag.activeUsers = await _context.Users.CountAsync(x=>!x.isActive);
            ViewBag.unreadMessages = await _context.UserMessages.CountAsync(x => !x.IsRead);
            ViewBag.deletedMessages = await _context.UserMessages.CountAsync(x=>!x.IsDeleted);
            ViewBag.last24hours = await _context.UserMessages.CountAsync(x => x.SendDate >= last24);
            ViewBag.userCount = await _context.Users.CountAsync();
            ViewBag.userMessageCount = await _context.UserMessages.CountAsync();
            return View();
        }

        public async Task<IActionResult> Reports()
        {

           

           

            return View();
        }
        
    }
}
