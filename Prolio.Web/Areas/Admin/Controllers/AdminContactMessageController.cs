using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Prolio.Web.data;

namespace Prolio.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(AuthenticationSchemes = "AdminCookie", Roles = "Admin")]
    public class AdminContactMessageController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AdminContactMessageController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var contactMessages = await _context.Contacts.OrderByDescending(c => c.CreatedAt).ToListAsync(); ;
            return View(contactMessages);
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var contactMessages = await _context.Contacts.Where(c => c.Id == id).FirstOrDefaultAsync();
            if(contactMessages == null)
            {
                return NotFound();
            }
            if (!contactMessages.IsRead)
            {
                contactMessages.IsRead = true;
                await _context.SaveChangesAsync();
            }
            return View(contactMessages);
        }
        public async Task<IActionResult> MarksAsRead(int id)
        {
            var contactMessage = await _context.Contacts.Where(c => c.Id == id).FirstOrDefaultAsync();
            if(contactMessage == null)
            {
                return NotFound();
            }
            contactMessage.IsRead = true;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var contactMessage = await _context.Contacts.FirstOrDefaultAsync(c => c.Id == id);
            if(contactMessage == null)
            {
                return NotFound();
            }
            return View(contactMessage);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contactMessage = await _context.Contacts.FirstOrDefaultAsync(c => c.Id == id);
            if (contactMessage == null)
            {
                return NotFound();
            }
            _context.Contacts.Remove(contactMessage);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
