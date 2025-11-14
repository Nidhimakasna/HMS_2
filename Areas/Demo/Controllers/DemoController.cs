using Microsoft.AspNetCore.Mvc;

namespace HMS.Areas.Demo.Controllers
{
    [Area("Demo")] 
    public class DemoController : Controller
    {
        [Route("Demo/Demo/DemoList")]
        public IActionResult DemoList()
        {
            return View("DemoList"); 
        }

        [Route("Demo/Demo/DemoAddEdit")]
        public IActionResult DemoAddEdit()
        {
            return View("DemoAddEdit");
        }
    }
}
