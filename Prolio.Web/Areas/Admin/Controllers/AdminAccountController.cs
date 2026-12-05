using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Prolio.Web.data;
using Prolio.Web.Models.ViewModel;
using System.Security.Claims;
using System.Text;

namespace PPAPP.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminAccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AdminAccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Admin Login Page
        [AllowAnonymous]
        [HttpGet]
        public IActionResult AdminSignin()
        {
            return View();
        }
        // Admin Login Post
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdminSignin(SigninViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Find Admin by Username
            var existingUser = _context.Users.FirstOrDefault(u => u.Username == model.Username && u.Role == "Admin" && u.IsActive == true);
            if (existingUser == null)
            {
                TempData["errorMessage"] = "Invalid admin credentials!";
                return View(model);
            }
            // Verify Password
            bool isValid = DecryptPassword(existingUser.Password) == model.Password;
            if (!isValid)
            {
                TempData["errorMessage"] = "Invalid admin credentials!";
                return View(model);
            }
            // Create Admin Claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, existingUser.Id.ToString()),

                new Claim(ClaimTypes.Name, existingUser.Username),

                new Claim(ClaimTypes.Email, existingUser.Email),

                new Claim(ClaimTypes.Role, existingUser.Role)
            };

            var identity = new ClaimsIdentity(claims, "AdminCookie");
            var principal = new ClaimsPrincipal(identity);
            // Admin Authentication
            await HttpContext.SignInAsync("AdminCookie", principal, new AuthenticationProperties
            {
                IsPersistent = model.RememberMe
            }
            );

            HttpContext.Session.SetString("AdminUsername", existingUser.Username);
            return RedirectToAction("AdminList", "AdminDashboard", new { area = "Admin" }
            );
        }
        // Password Decryption
        public static string DecryptPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return string.Empty;
            }

            byte[] encryptedPassword =
                Convert.FromBase64String(password);
            return Encoding.ASCII.GetString(encryptedPassword);
        }

        // Admin Logout
        [Authorize(AuthenticationSchemes = "AdminCookie", Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdminLogout()
        {
            await HttpContext.SignOutAsync("AdminCookie");

            HttpContext.Session.Remove("AdminUsername");

            return RedirectToAction(
                "AdminSignin",
                "AdminAccount",
                new { area = "Admin" }
            );
        }
    }
}
