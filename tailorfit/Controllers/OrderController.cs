using Microsoft.AspNetCore.Mvc;

namespace tailorfit.Controllers
{
    public class OrderController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
