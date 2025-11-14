using ClosedXML.Excel;
using HMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HMS.Controllers
{
    [CheckAccess]
    public class DoctorDepartmentController : Controller
    {
        private IConfiguration _configuration;
        public DoctorDepartmentController(IConfiguration configuration)
        {
            _configuration = configuration;

        }

        public IActionResult Index()
        {
            return View();
        }

        #region Update
        public IActionResult DoctorDepartmentAddEdit(int? id)
        {
            DoctorDepartmentClass model = new DoctorDepartmentClass();
            ViewBag.Doctors = GetDoctors();
            ViewBag.Departments = GetDepartments();

            if (id.HasValue)
            {
                string connectionString = _configuration.GetConnectionString("ConnectionString");
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "PR_DoctorDepartment_SelectByPK";
                    command.Parameters.AddWithValue("@DoctorDepartmentID", id.Value);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            model.DoctorDepartmentID = Convert.ToInt32(reader["DoctorDepartmentID"]);
                            model.DoctorID = Convert.ToInt32(reader["DoctorID"]);
                            model.DepartmentID = Convert.ToInt32(reader["DepartmentID"]);
                            model.Created = Convert.ToDateTime(reader["Created"]);
                            model.Modified = Convert.ToDateTime(reader["Modified"]);
                            model.UserID = Convert.ToInt32(reader["UserID"]);
                        }
                    }
                }
            }
            return View(model);
        }
        #endregion


        #region Add
        [HttpPost]
        public IActionResult DoctorDepartmentAddEdit(DoctorDepartmentClass model)
        {
            if (ModelState.IsValid)
            {
                string connectionString = _configuration.GetConnectionString("ConnectionString");
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;

                    if (model.DoctorDepartmentID == 0)
                    {
                        command.CommandText = "PR_DoctorDepartment_Insert";
                        command.Parameters.AddWithValue("@DoctorID", model.DoctorID);
                        command.Parameters.AddWithValue("@DepartmentID", model.DepartmentID);
                        command.Parameters.AddWithValue("@Created", DateTime.Now);
                        command.Parameters.AddWithValue("@Modified", DateTime.Now);
                        command.Parameters.AddWithValue("@UserID", model.UserID);
                        command.ExecuteNonQuery();

                        TempData["SuccessMessage"] = "Doctor-Department assignment added successfully!";
                    }
                    else
                    {
                        command.CommandText = "PR_DoctorDepartment_UpdateByPK";
                        command.Parameters.AddWithValue("@DoctorDepartmentID", model.DoctorDepartmentID);
                        command.Parameters.AddWithValue("@DoctorID", model.DoctorID);
                        command.Parameters.AddWithValue("@DepartmentID", model.DepartmentID);
                        command.Parameters.AddWithValue("@Modified", DateTime.Now);
                        command.Parameters.AddWithValue("@Created", DateTime.Now); // 👈 ADD THIS
                        command.Parameters.AddWithValue("@UserID", model.UserID);
                        command.ExecuteNonQuery();

                        TempData["SuccessMessage"] = "Doctor-Department assignment updated successfully!";
                    }
                }
                return RedirectToAction("DoctorDepartmentList");
            }

            ViewBag.Doctors = GetDoctors();
            ViewBag.Departments = GetDepartments();

            TempData["ErrorMessage"] = "Please correct the errors and try again.";

            return View(model);
        }
        #endregion


        #region List
        public IActionResult DoctorDepartmentList()
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "PR_DoctorDepartment_SelectAll";
            SqlDataReader reader = command.ExecuteReader();
            DataTable table = new DataTable();
            table.Load(reader);
            return View(table);
        }
        #endregion


        #region Delete
        public IActionResult DoctorDepartmentDelete(int id)
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "PR_DoctorDepartment_DeleteByPK";
                command.Parameters.AddWithValue("@DoctorDepartmentID", id);
                command.ExecuteNonQuery();
            }
            TempData["SuccessMessage"] = "Doctor-Department assignment deleted successfully!";
            return RedirectToAction("DoctorDepartmentList");
        }
        #endregion


        #region Get Doctors for dropdown
        private List<DoctorClass> GetDoctors()
        {
            var list = new List<DoctorClass>();
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.Text;
                command.CommandText = "SELECT DoctorID, Name FROM Doctor WHERE IsActive=1";
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new DoctorClass
                        {
                            DoctorID = Convert.ToInt32(reader["DoctorID"]),
                            Name = reader["Name"].ToString()
                        });
                    }
                }
            }
            return list;
        }
        #endregion


        #region Get Departments for dropdown
        private List<DepartmentClass> GetDepartments()
        {
            var list = new List<DepartmentClass>();
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.Text;
                command.CommandText = "SELECT DepartmentID, DepartmentName FROM Department WHERE IsActive=1";
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new DepartmentClass
                        {
                            DepartmentID = Convert.ToInt32(reader["DepartmentID"]),
                            DepartmentName = reader["DepartmentName"].ToString()
                        });
                    }
                }
            }
            return list;
        }
        #endregion



        #region Excel
        public IActionResult ExportToExcel()
        {
            try
            {
                // Fetch data from database (same as UserList method)
                string connectionString = _configuration.GetConnectionString("ConnectionString");
                using SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();

                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "PR_DoctorDepartment_SelectAll";

                SqlDataReader reader = command.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);

                // Create Excel file using ClosedXML
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "Doctor");

                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);
                        stream.Position = 0;

                        return File(stream.ToArray(),
                                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                    "DoctorDepartmentList.xlsx");
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error exporting data: " + ex.Message;
                return RedirectToAction("DoctorDepartmentList");
            }
        }
        #endregion


        #region csv
        public IActionResult ExportToCSV()
        {
            try
            {
                // Step 1: Get data from database
                string connectionString = _configuration.GetConnectionString("ConnectionString");
                using SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();

                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "PR_DoctorDepartment_SelectAll";

                SqlDataReader reader = command.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);

                // Step 2: Convert DataTable to CSV string
                StringWriter sw = new StringWriter();

                // Write header row
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    sw.Write(dt.Columns[i]);
                    if (i < dt.Columns.Count - 1)
                        sw.Write(",");
                }
                sw.Write(sw.NewLine);

                // Write data rows
                foreach (DataRow row in dt.Rows)
                {
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        string cell = row[i].ToString();
                        cell = cell.Replace("\"", "\"\""); // escape quotes
                        sw.Write($"\"{cell}\""); // wrap in quotes

                        if (i < dt.Columns.Count - 1)
                            sw.Write(",");
                    }
                    sw.Write(sw.NewLine);
                }

                // Step 3: Return as downloadable CSV file
                byte[] csvBytes = System.Text.Encoding.UTF8.GetBytes(sw.ToString());

                return File(csvBytes, "text/csv", "DoctorDepartmentList.csv");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error exporting to CSV: " + ex.Message;
                return RedirectToAction("DoctorDepartmentList");
            }
        }

        #endregion
    }
}
