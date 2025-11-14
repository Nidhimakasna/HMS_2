using Microsoft.AspNetCore.Mvc;

namespace HMS.Controllers
{
    public class ProfileController : Controller
    {
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("FullName") == null)
            {
                return RedirectToAction("Index", "Login");
            }

            ViewBag.FullName = HttpContext.Session.GetString("FullName");
            ViewBag.Username = HttpContext.Session.GetString("Username");
            ViewBag.Email = HttpContext.Session.GetString("Email");

            return View();
        }

        public IActionResult ProfileDetail()
        {
            return View();
        }
        public IActionResult AccountSetting()
        {
            return View();

        }
        public IActionResult NeedHelp()
        {
            return View();

        }
    }
}
