using HMS.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;

namespace HMS.Controllers
{
    public class EmployeeController : Controller
    {
        private IConfiguration _configuration;

        public EmployeeController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            return View();
        }
        //List
        //public IActionResult EmployeeList()
        //{
        //    string connectionString = _configuration.GetConnectionString("ConnectionString");
        //    SqlConnection connection = new SqlConnection(connectionString);
        //    connection.Open();

        //    SqlCommand command = connection.CreateCommand();
        //    command.CommandType = CommandType.StoredProcedure;
        //    command.CommandText = "PR_Employee_SelectAll";
        //    SqlDataReader reader = command.ExecuteReader();

        //    DataTable table = new DataTable();
        //    table.Load(reader);

        //    return View(table);
        //}


        public IActionResult EmployeeList()
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand command= connection.CreateCommand();
            command.CommandType= CommandType.StoredProcedure;
            command.CommandText = "PR_Employee_SelectAll";
            SqlDataReader reader= command.ExecuteReader();
            DataTable table = new DataTable();
            table.Load(reader);
            return View(table);

        }

        //Delete
        public IActionResult EmployeeDelete(int EmployeeId)
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "PR_Employee_DeleteByPK";
            command.Parameters.AddWithValue("@EmployeeId", SqlDbType.Int).Value = EmployeeId;

            command.ExecuteNonQuery();
            return RedirectToAction("EmployeeList");

        }

        //Insert
        public IActionResult EmployeeAddEdit(EmployeeClass employee)
        {
            if (ModelState.IsValid)
            {
                employee.IsActive = true;
                employee.UpdatedAt = DateTime.Now;

                if (employee.EmployeeId == null || employee.EmployeeId == 0)
                {
                    employee.CreatedAt = DateTime.Now;
                }

                string connectionString = _configuration.GetConnectionString("ConnectionString");
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;

                    if (employee.EmployeeId == null || employee.EmployeeId == 0)
                    {
                        command.CommandText = "PR_Employee_Insert";
                    }
                    else
                    {
                        command.CommandText = "PR_Employee_UpdateByPK";
                        command.Parameters.AddWithValue("@EmployeeId", employee.EmployeeId);
                    }

                    command.Parameters.AddWithValue("@FirstName", employee.FirstName);
                    command.Parameters.AddWithValue("@LastName", employee.LastName);
                    command.Parameters.AddWithValue("@Email", employee.Email ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@PhoneNumber", employee.PhoneNumber ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@DateOfBirth", (object?)employee.DateOfBirth ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Gender", employee.Gender ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@HireDate", employee.HireDate);
                    command.Parameters.AddWithValue("@JobTitle", employee.JobTitle ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Department", employee.Department ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Salary", (object?)employee.Salary ?? DBNull.Value);
                    command.Parameters.AddWithValue("@IsActive", employee.IsActive);
                    command.Parameters.AddWithValue("@CreatedAt", employee.CreatedAt);
                    command.Parameters.AddWithValue("@UpdatedAt", employee.UpdatedAt);

                    command.ExecuteNonQuery();
                }

                return RedirectToAction("EmployeeList");
            }

            return View(new EmployeeClass());
        }
    }
}