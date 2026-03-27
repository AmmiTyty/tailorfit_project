using Microsoft.AspNetCore.Mvc;

namespace tailorfit.Controllers
{
    public class FittingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
