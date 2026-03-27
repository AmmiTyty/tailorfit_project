using Microsoft.AspNetCore.Mvc;

namespace tailorfit.Controllers
{
    public class CheckoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult PlaceOrder(string address)
        {
            return View("Success");
        }
    }
}