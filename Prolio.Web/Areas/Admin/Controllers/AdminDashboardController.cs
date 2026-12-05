using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Prolio.Web.data;

namespace Prolio.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(AuthenticationSchemes = "AdminCookie", Roles = "Admin")]
    public class AdminDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AdminDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> AdminList()
        {
            // Total Users
            ViewBag.TotalUsers = await _context.Users.CountAsync();

            // Total ContactMessages
            ViewBag.TotalContactMessages = await _context.Contacts.CountAsync();

            // UnRead ContactMessages
            ViewBag.TotalUnreadMessage = await _context.Contacts.CountAsync(m => !m.IsRead);

            // Latest Messages
            ViewBag.TotalRecentMessage = await _context.Contacts.OrderByDescending(m => m.CreatedAt).Take(5).ToListAsync();

            // Total Skills
            ViewBag.TotalSkill = await _context.Skills.CountAsync();
            return View();
        }
    }
}
