using Microsoft.AspNetCore.Mvc;

namespace HMS.Areas.Student.Controllers
{
    [Area("Student")]
    public class StudentController : Controller
    {
        [Route("Student/Student/StudentList")]
        public IActionResult StudentList()
        {
            return View("StudentList");
        }
        [Route("Student/Student/StudentAddEdit")]

        public IActionResult StudentAddEdit()
        {
            return View("StudentAddEdit");
        }
    }
}
