using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Prolio.Web.data;

namespace Prolio.Web.Controllers
{
    public class AboutController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AboutController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Authorize]
        public async Task<IActionResult> getAbout()
        {
            var about = await _context.Abouts.OrderByDescending(a => a.CreatedAt).FirstOrDefaultAsync();
            return View(about);
        }
    }
}
