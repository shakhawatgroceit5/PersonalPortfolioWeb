using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Prolio.Web.data;
using Prolio.Web.Models;
using Prolio.Web.Models.ViewModel;
using System.Security.Claims;
using System.Text;

namespace Prolio.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Signin()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Signin(SigninViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existingUser = _context.Users.Where(u => u.Username == model.Username).FirstOrDefault();
                if(existingUser != null)
                {
                    bool isValid = (existingUser.Username == model.Username && DecryptPassword(existingUser.Password) == model.Password);
                    if (isValid)
                    {
                        var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, model.Username) }, CookieAuthenticationDefaults.AuthenticationScheme);
                        var principal = new ClaimsPrincipal(identity);
                        HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
                        HttpContext.Session.SetString("Username", model.Username);
                        return RedirectToAction("Home", "Home");
                    }
                    else
                    {
                        TempData["errorMessage"] = "Invalid username or password.";
                        return View(model);
                    }
                }
                else
                {
                    TempData["errorMessage"] = "Username not found.";
                    return View(model);
                }
            }
            else
            {
                return View(model);
            }
        }
        // PasswordHash
        public static string EncryptPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return string.Empty;
            }
            else
            {
                byte[] storePassword = ASCIIEncoding.ASCII.GetBytes(password);
                string encryptedPassword = Convert.ToBase64String(storePassword);
                return encryptedPassword;
            }
        }
        public static string DecryptPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return string.Empty;
            }
            else
            {
                byte[] encryptedPassword = Convert.FromBase64String(password);
                string decryptPassword = ASCIIEncoding.ASCII.GetString(encryptedPassword);
                return decryptPassword;
            }
        }
        // Logout
        public IActionResult LogOut()
        {
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            var storedCookies = Request.Cookies.Keys;
            foreach (var cookies in storedCookies)
            {
                Response.Cookies.Delete(cookies);
            }
            return RedirectToAction("Home", "Home");
        }
        [HttpGet]
        public IActionResult Signup()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Signup(SignupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new User
                {
                    Username = model.Username,
                    Email = model.Email,
                    Password = EncryptPassword(model.Password),
                    Mobile = model.Mobile,
                    Role = "User",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Users.Add(user);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "User registered successfully!";
                return RedirectToAction("Signin");
            }
            else
            {
                TempData["ErrorMessage"] = "Please Enter form can't be submitted";
            }
            return View(model);
        }
    }
}
