using Microsoft.AspNetCore.Mvc;
using tailorfit.Data;
using System.Linq;

namespace tailorfit.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            var users = _context.Users.ToList();
            return View(users);
        }

        public IActionResult BlockUser(int id)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == id);

            if (user != null)
            {
                user.IsBlocked = true;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        public IActionResult UnblockUser(int id)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == id);

            if (user != null)
            {
                user.IsBlocked = false;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}