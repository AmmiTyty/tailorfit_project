using Microsoft.AspNetCore.Mvc;
using tailorfit.Models;
using tailorfit.Data;
using System.Linq;

namespace tailorfit.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // REGISTER
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                // ✅ Ensure role is always set
                if (string.IsNullOrEmpty(user.Role))
                {
                    user.Role = "Buyer";
                }

                _context.Users.Add(user);
                _context.SaveChanges();

                return RedirectToAction("Login");
            }

            return View(user);
        }

        // LOGIN
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(User user)
        {
            var existingUser = _context.Users
                .FirstOrDefault(u => u.Email == user.Email && u.Password == user.Password);

            if (existingUser != null)
            {
                // ✅ BLOCK CHECK
                if (existingUser.IsBlocked)
                {
                    ViewBag.Error = "Your account has been blocked.";
                    return View();
                }

                // ✅ SAVE SESSION
                HttpContext.Session.SetString("UserEmail", existingUser.Email ?? "");
                HttpContext.Session.SetString("UserRole", existingUser.Role ?? "");
                HttpContext.Session.SetInt32("UserId", existingUser.Id);

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Invalid email or password";
            return View();
        }

        // LOGOUT
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}