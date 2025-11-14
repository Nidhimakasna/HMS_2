using System;
using System.Data.SqlClient;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using HMS.Models;
using Newtonsoft.Json;
using System.Globalization;
using System.Collections.Generic;

namespace HMS.Controllers
{

    public class DashboardController : Controller
    {
        private readonly IConfiguration _configuration;
        public DashboardController(IConfiguration configuration) => _configuration = configuration;



       
        public IActionResult Index()
        {
            var model = new DashboardClass();
            string connectionString = _configuration.GetConnectionString("ConnectionString");

            if (string.IsNullOrWhiteSpace(connectionString))
                return Content("Error: Connection string not found.");

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Counts
                    using (var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Doctor", con))
                        model.DoctorCount = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);

                    using (var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Patient", con))
                        model.PatientCount = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);

                    using (var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Appointment", con))
                        model.AppointmentCount = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);

                    using (var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Department", con))
                        model.DepartmentCount = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);

                    // Monthly Appointment Count (Line Chart)
                    var monthCounts = Enumerable.Repeat(0, 12).ToArray();
                    using (var cmd = new SqlCommand(
                        @"SELECT MONTH(AppointmentDate) AS MonthNum, COUNT(*) AS Count 
                          FROM dbo.Appointment
                          GROUP BY MONTH(AppointmentDate)
                          ORDER BY MonthNum", con))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int monthIndex = Convert.ToInt32(reader["MonthNum"]) - 1;
                                monthCounts[monthIndex] = Convert.ToInt32(reader["Count"]);
                            }
                        }
                    }
                    for (int i = 0; i < 12; i++)
                    {
                        model.ChartData.Add(new AppointmentChartData
                        {
                            AppointmentStatus = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(i + 1),
                            Count = monthCounts[i]
                        });
                    }

                   

                    // Appointments Status Distribution (Pie/Donut Chart)
                    using (var cmdStatus = new SqlCommand(
                        @"SELECT AppointmentStatus, COUNT(*) AS Count 
                          FROM dbo.Appointment
                          GROUP BY AppointmentStatus", con))
                    {
                        var statusLabels = new List<string>();
                        var statusData = new List<int>();
                        using (var reader = cmdStatus.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                statusLabels.Add(reader["AppointmentStatus"].ToString());
                                statusData.Add(Convert.ToInt32(reader["Count"]));
                            }
                        }
                        ViewBag.ChartStatusLabels = JsonConvert.SerializeObject(statusLabels);
                        ViewBag.ChartStatusData = JsonConvert.SerializeObject(statusData);
                    }
                }

                // Serialize for Chart.js
                ViewBag.ChartLabels = JsonConvert.SerializeObject(model.ChartData.Select(x => x.AppointmentStatus));
                ViewBag.ChartData = JsonConvert.SerializeObject(model.ChartData.Select(x => x.Count));
            }
            catch (Exception ex)
            {
                return Content("Error: " + ex.Message);
            }

            return View(model);
        }



        public IActionResult Dashboard()
        {
            // Session read
            string userName = HttpContext.Session.GetString("UserName");
            string email = HttpContext.Session.GetString("EmailAddress");

            if (!string.IsNullOrEmpty(userName))
            {
                ViewBag.Message = "Session working! Welcome " + userName;
            }
            else
            {
                ViewBag.Message = "Session NOT set!";
            }

            return View();
        }

    }
}
