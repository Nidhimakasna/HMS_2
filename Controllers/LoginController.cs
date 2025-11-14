

using DocumentFormat.OpenXml.Spreadsheet;
using HMS.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace HMS.Controllers
{
    public class LoginController : Controller
    {
        private readonly IConfiguration _configuration;

        public LoginController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // GET: Login Page
        [HttpGet]
        public IActionResult Index()
        {
            return View("Login");
        }

        [HttpPost]
        public IActionResult Index(UserLoginModel model)
        {
            if (ModelState.IsValid)
            {
                bool userExists = false;

                using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("ConnectionString")))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "SELECT Username, Email FROM [dbo].[User] WHERE Username=@Username AND Password=@Password",
                        conn
                    );
                    cmd.Parameters.AddWithValue("@Username", model.Username);
                    cmd.Parameters.AddWithValue("@Password", model.Password);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            userExists = true;

                            HttpContext.Session.SetString("UserName", reader["Username"].ToString());
                            HttpContext.Session.SetString("EmailAddress", reader["Email"].ToString());

                            // ✅ Randomly assign gender for avatar
                            Random rand = new Random();
                            string gender = rand.Next(0, 2) == 0 ? "male" : "Female";
                            HttpContext.Session.SetString("Gender", gender);
                        }
                    }
                }

                if (userExists)
                {
                    return RedirectToAction("Index", "Dashboard");
                }
                else
                {
                    ViewBag.ErrorMessage = "Invalid Username or Password. Please register first!";
                    return View("Login", model);
                }
            }

            return View("Login", model);
        }

        //public IActionResult Index(UserLoginModel model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        bool userExists = false;

        //        using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("ConnectionString")))
        //        {
        //            conn.Open();
        //            SqlCommand cmd = new SqlCommand(
        //                "SELECT Username, Email FROM [dbo].[User] WHERE Username=@Username AND Password=@Password",
        //                conn
        //            );
        //            cmd.Parameters.AddWithValue("@Username", model.Username);
        //            cmd.Parameters.AddWithValue("@Password", model.Password);

        //            using (SqlDataReader reader = cmd.ExecuteReader())
        //            {
        //                if (reader.Read())
        //                {
        //                    userExists = true;

        //                    HttpContext.Session.SetString("UserName", reader["Username"].ToString());
        //                    HttpContext.Session.SetString("EmailAddress", reader["Email"].ToString());

        //                }
        //            }
        //        }

        //        if (userExists)
        //        {
        //            // ✅ Login Success → Dashboard page
        //            return RedirectToAction("Index", "Dashboard");
        //        }
        //        else
        //        {
        //            // ❌ User not found → Show error on same page
        //            ViewBag.ErrorMessage = "Invalid Username or Password. Please register first!";
        //            return View("Login", model);
        //        }
        //    }

        //    return View("Login", model);
        //}

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Login");
        }


       
    }
}

