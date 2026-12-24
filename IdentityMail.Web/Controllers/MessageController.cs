using IdentityMail.Web.Context;
using IdentityMail.Web.DTOs.FeedbackDtos;
using IdentityMail.Web.DTOs.UserMessageDtos;
using IdentityMail.Web.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMail.Web.Controllers
{
    [Authorize]
    public class MessageController(UserManager<AppUser> _userManager,
                                   AppDbContext _context) : Controller
    {
        // Kategori listesini değiştirmek için sadece burayı düzenle
        private static readonly string[] CategoryList = { "İş", "Kişisel", "Fatura", "Okul", "Alışveriş" };

        public async Task<IActionResult> Index(int? id, string? category, string? status)
        {

            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            ViewBag.fullName = user.FirstName + " " + user.LastName;

            var query = _context.UserMessages
                .Include(x => x.Sender)
                .Where(x => x.ReceiverId == user.Id && !x.IsDeleted);

            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(x => x.Category == category);
            }

            if (status == "unread")
            {
                query = query.Where(x => !x.IsRead);
            }
            else if (status == "read")
            {
                query = query.Where(x => x.IsRead);
            }

            ViewBag.ActiveStatus = status;

            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(x => x.Category == category);
            }

            var messages = await query.ToListAsync();

            ViewBag.Categories = CategoryList;
            ViewBag.ActiveCategory = category;

            if (id.HasValue)
            {
                var opened = messages.FirstOrDefault(x => x.Id == id.Value);

                if (opened != null && !opened.IsRead)
                {
                    opened.IsRead = true;
                    await _context.SaveChangesAsync();
                }

                ViewBag.SelectedMail = opened;
            }
           
            return View(messages);
        }

        public async Task<IActionResult> Sent(int? id)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            ViewBag.fullName = user.FirstName + " " + user.LastName;

            var messages = await _context.UserMessages
                .Include(x => x.Receiver)
                .Where(x => x.SenderId == user.Id)
                .OrderByDescending(x => x.SendDate)
                .ToListAsync();

            if (id.HasValue)
            {
                ViewBag.SelectedMail = messages.FirstOrDefault(x => x.Id == id.Value);
            }

            return View(messages);
        }

        public async Task<IActionResult> Starred(int? id)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            ViewBag.fullName = user.FirstName + " " + user.LastName;

            var messages = await _context.UserMessages
                .Include(x => x.Sender)
                .Where(x => x.ReceiverId == user.Id && x.IsImportant && !x.IsDeleted)
                .OrderByDescending(x => x.SendDate)
                .ToListAsync();

            if (id.HasValue)
            {
                ViewBag.SelectedMail = messages.FirstOrDefault(x => x.Id == id.Value);
            }

            return View(messages);
        }

        public async Task<IActionResult> Trash(int? id)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            ViewBag.fullName = user.FirstName + " " + user.LastName;

            var messages = await _context.UserMessages
                .Include(x => x.Sender)
                .Where(x => x.ReceiverId == user.Id && x.IsDeleted)
                .OrderByDescending(x => x.SendDate)
                .ToListAsync();

            if (id.HasValue)
            {
                ViewBag.SelectedMail = messages.FirstOrDefault(x => x.Id == id.Value);
            }

            return View(messages);
        }

        [HttpPost]
        public async Task<IActionResult> AssignCategory(int id, string? category, string returnUrl)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var message = await _context.UserMessages
                .FirstOrDefaultAsync(x => x.Id == id && x.ReceiverId == user.Id);

            if (message != null)
            {
                message.Category = CategoryList.Contains(category) ? category : null;
                await _context.SaveChangesAsync();
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", new { id });
        }

        [HttpPost]
        public async Task<IActionResult> ToggleImportant(int id, string returnUrl)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var message = await _context.UserMessages
                .FirstOrDefaultAsync(x => x.Id == id && x.ReceiverId == user.Id);

            if (message != null)
            {
                message.IsImportant = !message.IsImportant;
                await _context.SaveChangesAsync();
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", new { id });
        }

        [HttpPost]
        public async Task<IActionResult> MoveToTrash(int id)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var message = await _context.UserMessages
                .FirstOrDefaultAsync(x => x.Id == id && x.ReceiverId == user.Id);

            if (message != null)
            {
                message.IsDeleted = true;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Restore(int id)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var message = await _context.UserMessages
                .FirstOrDefaultAsync(x => x.Id == id && x.ReceiverId == user.Id);

            if (message != null)
            {
                message.IsDeleted = false;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Trash");
        }

        public IActionResult SendMail()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SendMail(SendMailDto sendMailDto)
        {
            var sender = await _userManager.FindByNameAsync(User.Identity.Name);
            var receiver = await _userManager.FindByEmailAsync(sendMailDto.ReceiverMail);
            if (receiver is null)
            {
                ModelState.AddModelError(string.Empty, "Girdiğiniz Mail ile sistemde kayıtlı kullanıcı bulunamadı.");
                return View(sendMailDto);
            }

            var newMessage = new UserMessage
            {
                SendDate = DateTime.Now,
                ReceiverId = receiver.Id,
                SenderId = sender.Id,
                Subject = sendMailDto.Subject,
                Body = sendMailDto.Body
            };

            _context.UserMessages.Add(newMessage);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> MailDetail(int? id)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var message = await _context.UserMessages
                .Include(x => x.Sender)
                .FirstOrDefaultAsync(x => x.Id == id && x.ReceiverId == user.Id);

            if (message == null)
                return NotFound();

            message.IsRead = true;
            await _context.SaveChangesAsync();

            return View(message);
        }

        [HttpGet]
        public IActionResult Feedback()
        {
            return View();
        }

        public async Task<IActionResult> Feedback(FeedbackDto feedback)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);

            var newFeedback = new Feedback
            {
                Subject = feedback.Subject,
                Description = feedback.Description,
                Category = feedback.Category,
                NotificationLevel = feedback.NotificationLevel,
                UserId = feedback.UserId,
            };
            var feedbacks = _context.Feedbacks.Add(newFeedback);
            await _context.SaveChangesAsync();
            return RedirectToAction("Feedback");
        }
    }
}