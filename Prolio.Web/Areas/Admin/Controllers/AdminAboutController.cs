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
    public class AdminAboutController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public AdminAboutController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var getAbouts = await _context.Abouts.ToListAsync();
            return View(getAbouts);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();   
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AboutViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string uniqueFileName = UploadImage(model);
                    var abouts = new About()
                    {
                        Name = model.Name,
                        Title = model.Title,
                        Description = model.Description,
                        Path = uniqueFileName,
                        CreatedAt = DateTime.UtcNow
                    };
                    // Save the new abouts to the database
                    await _context.Abouts.AddAsync(abouts);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Abouts created successfully.";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError(string.Empty, "Please correct the errors in the form.");
            }
            catch(Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"An error occurred while creating the abouts: {ex.Message}");
            }
            return View(model);
        }
        // Helper method to upload the image and return the unique file name
        private string UploadImage(AboutViewModel model)
        {
            string uniqueFileName = string.Empty;
            if(model.ImagePath != null)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "Admin/assets/about/");
                uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImagePath.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    model.ImagePath.CopyTo(fileStream);
                }
            }
            return uniqueFileName;
        }
        // GET: Admin/AdminAbout/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            else
            {
                var data = _context.Abouts.Where(a => a.Id == id).FirstOrDefault();
                if (data != null)
                {
                    string deleteFromFolder = Path.Combine(_webHostEnvironment.WebRootPath, "Admin/assets/about");
                    string currentImage = Path.Combine(Directory.GetCurrentDirectory(), deleteFromFolder, data.Path);
                    if (currentImage != null)
                    {
                        if (System.IO.File.Exists(currentImage))
                        {
                            System.IO.File.Delete(currentImage);
                        }
                    }
                    _context.Abouts.Remove(data);
                    _context.SaveChanges();
                    TempData["Success"] = "Record Deleted !";
                }
            }
            return RedirectToAction("Index");
        }
        // GET: Admin/AdminAbout/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            else
            {
                var about = await _context.Abouts.Where(a => a.Id == id).FirstOrDefaultAsync();
                if (about != null)
                {
                    return View(about);
                }
            }
            return RedirectToAction("Index");
        }
        // GET: Admin/AdminAbout/Update/5
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            else
            {
                var about = await _context.Abouts.Where(a => a.Id == id).FirstOrDefaultAsync();
                return View(about);
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(AboutViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var about = _context.Abouts.Where(a => a.Id == model.Id).SingleOrDefault();
                    string uniqueFileName = string.Empty;
                    if (model.ImagePath != null)
                    {
                        if (about.Path != null)
                        {
                            string filepath = Path.Combine(_webHostEnvironment.WebRootPath, "Admin/assets/about/", about.Path);
                            if (System.IO.File.Exists(filepath))
                            {
                                System.IO.File.Delete(filepath);
                            }
                        }
                        uniqueFileName = UploadImage(model);
                    }
                    about.Name = model.Name;
                    about.Title = model.Title;
                    about.Description = model.Description;
                    if (model.ImagePath != null)
                    {
                        about.Path = uniqueFileName;
                    }
                    _context.Abouts.Update(about);
                    _context.SaveChanges();
                    TempData["Success"] = "Record Updated Successfully";
                }
                else
                {
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            return RedirectToAction("Index");
        }
    }
}
