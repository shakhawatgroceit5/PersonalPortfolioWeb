using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Prolio.Web.data;

namespace Prolio.Web.Controllers
{
    public class SkillController : Controller
    {
        private readonly ApplicationDbContext _context;
        public SkillController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Authorize]
        public async Task<IActionResult>getSkill()
        {
            var skills = await _context.Skills.Where(s => s.IsActive).OrderBy(s => s.Id).ToListAsync();
            return View(skills);
        }
    }
}
