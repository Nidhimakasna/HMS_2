using ClosedXML.Excel;
using HMS.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Reflection.PortableExecutable;

namespace HMS.Controllers
{
    [CheckAccess]
    public class DepartmentController : Controller
    {
        private IConfiguration _configuration;
        public DepartmentController(IConfiguration configuration)
        {
            _configuration = configuration;

        }

        #region index
        public IActionResult Index()
        {
            var model = new DepartmentDashboardViewModel();
            string connectionString = _configuration.GetConnectionString("ConnectionString");

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // 1) Total Departments
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Department", conn))
                {
                    model.TotalDepartments = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // 2) Active Departments
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Department WHERE IsActive = 1", conn))
                {
                    model.ActiveDepartments = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // 3) Inactive Departments
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Department WHERE IsActive = 0", conn))
                {
                    model.InactiveDepartments = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // 4) New This Month
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Department WHERE MONTH(Created) = MONTH(GETDATE()) AND YEAR(Created) = YEAR(GETDATE())", conn))
                {
                    model.NewThisMonth = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // 5) Recent Departments - TOP 5
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT TOP 5 DepartmentID, DepartmentName, Description, Created FROM Department ORDER BY Created DESC", conn))
                {
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            int id = rdr["DepartmentID"] != DBNull.Value ? Convert.ToInt32(rdr["DepartmentID"]) : 0;
                            string name = rdr["DepartmentName"] != DBNull.Value ? rdr["DepartmentName"].ToString() : "";
                            string desc = rdr["Description"] != DBNull.Value ? rdr["Description"].ToString() : "";
                            DateTime created = rdr["Created"] != DBNull.Value ? Convert.ToDateTime(rdr["Created"]) : DateTime.MinValue;

                            model.RecentDepartments.Add(new RecentDepartment
                            {
                                DepartmentID = id,
                                DepartmentName = name,
                                Description = desc,
                                CreatedDate = created
                            });
                        }
                    }
                }

                conn.Close();
            }

            return View(model); // Views/Dashboard/DepartmentDashboard.cshtml
        }
        #endregion


        #region list
        public IActionResult DepartmentList()
        {
            string ConnectionString = this._configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(ConnectionString);
            connection.Open();

            SqlCommand command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "PR_Department_SelectAll";
            SqlDataReader reader = command.ExecuteReader();



            DataTable table = new DataTable();
            table.Load(reader);

            return View(table);
        }
        #endregion


        #region add
        public IActionResult DepartmentAddEdit(DepartmentClass departmentClass)
        {
            if (ModelState.IsValid)
            {
                departmentClass.IsActive = true;
                departmentClass.Created = DateTime.Now;
                departmentClass.Modified = DateTime.Now;

                string ConnectionString = this._configuration.GetConnectionString("ConnectionString");
                SqlConnection connection = new SqlConnection(ConnectionString);
                connection.Open();
                departmentClass.UserID = 1;


                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;

                if (departmentClass.DepartmentID == null)
                {
                    command.CommandText = "PR_Department_Insert";
                    TempData["Message"] = "Department added successfully!";

                }
                else
                {
                    command.CommandText = "PR_Department_UpdateByPK";
                    command.Parameters.AddWithValue("@DepartmentID", departmentClass.DepartmentID);
                    TempData["Message"] = "Department updated successfully!";

                }

                command.Parameters.AddWithValue("@DepartmentName", departmentClass.DepartmentName);
                command.Parameters.AddWithValue("@Description", departmentClass.Description);
                command.Parameters.AddWithValue("@IsActive", departmentClass.IsActive);
                command.Parameters.AddWithValue("@Created", departmentClass.Created);
                command.Parameters.AddWithValue("@Modified", departmentClass.Modified);
                command.Parameters.AddWithValue("@UserID", departmentClass.UserID);

                command.ExecuteNonQuery();
                return RedirectToAction("DepartmentList");

            }
            return View(departmentClass);



        }
        #endregion


        #region update
        public IActionResult DepartmentUpdate(int DepartmentID)
        {


            string connectionString = _configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "PR_Department_SelectByPK";
            command.Parameters.AddWithValue("@DepartmentID", SqlDbType.Int).Value = DepartmentID;
            SqlDataReader reader = command.ExecuteReader();
            DataTable table = new DataTable();
            table.Load(reader);
            DepartmentClass model = new DepartmentClass();
            foreach (DataRow dr in table.Rows)
            {



                model.DepartmentID = Convert.ToInt32(dr["DepartmentID"].ToString());
                model.DepartmentName = dr["DepartmentName"].ToString();
                model.Description = dr["Description"].ToString();

            }
            return View("DepartmentAddEdit", model);
        }
        #endregion


        #region delete
        public IActionResult DepartmentDelete(int DepartmentID)
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();
                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "PR_Department_DeleteByPK";
                command.Parameters.AddWithValue("@DepartmentID", SqlDbType.Int).Value = DepartmentID;

                command.ExecuteNonQuery();
                TempData["Message"] = "Department deleted successfully!";
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    TempData["Error"] = "Cannot delete Department. It is referenced by other data.";
                }
                else
                {
                    TempData["Error"] = "Error: " + ex.Message;
                }
            }
            finally
            {
                connection.Close();
            }

            return RedirectToAction("DepartmentList");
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
                command.CommandText = "PR_Department_SelectAll";

                SqlDataReader reader = command.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);

                // Create Excel file using ClosedXML
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "Departments");

                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);
                        stream.Position = 0;

                        return File(stream.ToArray(),
                                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                    "DepartmentList.xlsx");
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error exporting data: " + ex.Message;
                return RedirectToAction("DepartmentList");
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
                command.CommandText = "PR_Department_SelectAll";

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

                return File(csvBytes, "text/csv", "DepartmentList.csv");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error exporting to CSV: " + ex.Message;
                return RedirectToAction("DepartmentList");
            }
        }

        #endregion
    }
}