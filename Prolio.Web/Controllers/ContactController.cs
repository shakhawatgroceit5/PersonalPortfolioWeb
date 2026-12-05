using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Prolio.Web.data;
using Prolio.Web.Models;
using Prolio.Web.Models.ViewModel;

namespace Prolio.Web.Controllers
{
    public class ContactController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ContactController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult ContactMessages()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ContactMessages(ContactViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var contactMessages = new Contact()
            {
                Name = model.Name,
                Email = model.Email,
                Subject = model.Subject,
                Message = model.Message,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };
            await _context.Contacts.AddAsync(contactMessages);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Your message has been sent successfully.";
            return RedirectToAction("Index");
        }
    }
}
