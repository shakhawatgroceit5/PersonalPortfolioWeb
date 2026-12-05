using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Prolio.Web.data;
using Prolio.Web.Models;
using Prolio.Web.Models.ViewModel;

namespace Prolio.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(AuthenticationSchemes = "AdminCookie", Roles = "Admin")]
    public class AdminSkillController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AdminSkillController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var skills = await _context.Skills.ToListAsync();
            return View(skills);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SkillViewModel model)
        {
            if (ModelState.IsValid)
            {
                var skill = new Skill()
                {
                    Name = model.Name,
                    Level = model.Level,
                    Category = model.Category,
                    IsActive = model.IsActive,
                    CreatedAt = DateTime.UtcNow
                };
                await _context.Skills.AddAsync(skill);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            else
            {
                TempData["Error"] = "Empty Field Can't be Submitted";
                return View(model);

            }
        }

        // Additional actions for Update and Delete can be added here
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var skill = await _context.Skills.FirstOrDefaultAsync(s => s.Id == id);
            if (skill == null)
            {
                return NotFound();
            }
            return View(skill);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var skill = await _context.Skills.FirstOrDefaultAsync(s => s.Id == id);
            if (skill == null)
            {
                return NotFound();
            }
            _context.Skills.Remove(skill);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        // Additional actions for Update and Delete can be added here
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var skill = await _context.Skills.FirstOrDefaultAsync(s => s.Id == id);
            if (skill == null)
            {
                return NotFound();
            }
            var result = new SkillViewModel()
            {
                Id = skill.Id,
                Name = skill.Name,
                Level = skill.Level,
                Category = skill.Category,
                IsActive = skill.IsActive,
                CreatedAt = skill.CreatedAt
            };
            return View(result);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(SkillViewModel model)
        {
            var skill = new Skill()
            {
                Id = model.Id,
                Name = model.Name,
                Level = model.Level,
                Category = model.Category,
                IsActive = model.IsActive,
                CreatedAt = model.CreatedAt
            };
            _context.Skills.Update(skill);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
