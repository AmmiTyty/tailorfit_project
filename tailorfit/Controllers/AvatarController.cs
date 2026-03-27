using Microsoft.AspNetCore.Mvc;
using tailorfit.Models;

namespace tailorfit.Controllers
{
    public class AvatarController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Generate(Measurement m)
        {
            string size = "";

            // Determine body size
            if (m.Bust < 90 && m.Waist < 75)
            {
                size = "small";
            }
            else if (m.Bust < 105)
            {
                size = "medium";
            }
            else
            {
                size = "large";
            }

            // Assign images
            ViewBag.FrontImage = $"/avatars/{size}_front.png";
            ViewBag.SideImage = $"/avatars/{size}_side.png";

            return View("Result");
        }
    }
}