using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TadawulAcademy.Data;
using TadawulAcademy.Models;

namespace TadawulAcademy.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly PasswordHasher<AppUser> _hasher = new PasswordHasher<AppUser>();

        public AccountController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ----- Sign up: receive the form, validate it, save it in the database -----
        [HttpGet]
        public IActionResult SignUp()
        {
            return View(new SignUpViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignUp(SignUpViewModel model)
        {
            var email = (model.Email ?? "").Trim().ToLower();
            var level = model.Level;
            if (level != "beginner" && level != "some" && level != "experienced")
            {
                ModelState.AddModelError("Level", "Please choose your experience.");
            }
            if (ModelState.IsValid && await _db.AppUsers.AnyAsync(u => u.Email == email))
            {
                ModelState.AddModelError("Email", "This email is already registered. Please log in.");
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new AppUser();
            user.FullName = model.FullName.Trim();
            user.Email = email;
            user.Level = level;
            user.PasswordHash = _hasher.HashPassword(user, model.Password);
            _db.AppUsers.Add(user);
            await _db.SaveChangesAsync();

            // Session: the new user is logged in
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.FullName);
            return RedirectToAction("MyAccount");
        }

        // ----- Login -----
        [HttpGet]
        public IActionResult Login(string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var email = model.Email.Trim().ToLower();
            var user = await _db.AppUsers.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null || _hasher.VerifyHashedPassword(user, user.PasswordHash, model.Password) == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "Wrong email or password.");
                return View(model);
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.FullName);
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("MyAccount");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // ----- My account: shows the session and cookies -----
        public async Task<IActionResult> MyAccount()
        {
            var id = HttpContext.Session.GetInt32("UserId");
            if (id == null)
            {
                return RedirectToAction("Login", new { returnUrl = "/Account/MyAccount" });
            }
            var user = await _db.AppUsers.FindAsync(id.Value);
            if (user == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login");
            }
            ViewBag.SessionId = HttpContext.Session.Id;
            ViewBag.PageViews = HttpContext.Session.GetInt32("PageViews") ?? 0;
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ClearCookies()
        {
            Response.Cookies.Delete("LastVisit");
            Response.Cookies.Delete("TextSize");
            return RedirectToAction("MyAccount");
        }
    }
}
