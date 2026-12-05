using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Prolio.Web.data;
using Prolio.Web.Models;

namespace Prolio.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Home()
        {
            ViewBag.about = await _context.Abouts.OrderByDescending(a => a.CreatedAt).FirstOrDefaultAsync();
            return View();
        }
    }
}
