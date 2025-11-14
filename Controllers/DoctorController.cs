using System.Data.SqlClient;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using HMS.Models;
using System.Reflection;
using NuGet.Protocol.Plugins;
using ClosedXML.Excel;


namespace HMS.Controllers
{
    [CheckAccess]
    public class DoctorController : Controller
    {
        private IConfiguration _configuration;
        public DoctorController(IConfiguration configuration)
        {
            _configuration = configuration;

        }
        #region index

        public IActionResult Index()
        {
            var model = new DoctorDashboardViewModel();
            string connectionString = _configuration.GetConnectionString("ConnectionString");

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Total Doctors
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Doctor", conn))
                {
                    model.TotalDoctors = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // Active Doctors
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Doctor WHERE IsActive = 1", conn))
                {
                    model.ActiveDoctors = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // Inactive Doctors
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Doctor WHERE IsActive = 0", conn))
                {
                    model.InactiveDoctors = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // Doctors Added This Month
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT COUNT(*) 
              FROM Doctor 
              WHERE MONTH(Created) = MONTH(GETDATE()) 
              AND YEAR(Created) = YEAR(GETDATE())", conn))
                {
                    model.NewThisMonth = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // Recent 5 Doctors
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT TOP 5 DoctorID, Name, Phone, Email, Qualification, Specialization, IsActive, Created 
              FROM Doctor 
              ORDER BY Created DESC", conn))
                {
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            var doctor = new RecentDoctor
                            {
                                DoctorID = rdr["DoctorID"] != DBNull.Value ? Convert.ToInt32(rdr["DoctorID"]) : 0,
                                Name = rdr["Name"]?.ToString() ?? "",
                                Phone = rdr["Phone"]?.ToString() ?? "",
                                Email = rdr["Email"]?.ToString() ?? "",
                                Qualification = rdr["Qualification"]?.ToString() ?? "",
                                Specialization = rdr["Specialization"]?.ToString() ?? "",
                                IsActive = rdr["IsActive"] != DBNull.Value && Convert.ToBoolean(rdr["IsActive"]),
                                RegistrationDate = rdr["Created"] != DBNull.Value ? Convert.ToDateTime(rdr["Created"]) : DateTime.MinValue
                            };

                            model.RecentDoctors.Add(doctor);
                        }
                    }
                }

                conn.Close();
            }

            return View(model); // 👈 aa model DoctorIndex.cshtml ma jase
        }    
        #endregion


        #region list
        public IActionResult DoctorList()
        {
            string connectionString = this._configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "PR_Doctor_SelectAll";
            SqlDataReader reader = command.ExecuteReader();



            DataTable table = new DataTable();
            table.Load(reader);

            return View(table);
        }
        #endregion
        

        #region add
        public IActionResult DoctorAddEdit(DoctorClass doctorClass)
        {
            if (ModelState.IsValid)
            {
                doctorClass.IsActive = true;
                doctorClass.Created = DateTime.Now;
                doctorClass.Modified = DateTime.Now;
                doctorClass.UserID = 1;

                string connectionString = _configuration.GetConnectionString("ConnectionString");
                SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();

                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;

                if (doctorClass.DoctorID == null)
                {
                    command.CommandText = "PR_Doctor_Insert";
                    TempData["Message"] = "Doctor added successfully!";

                }
                else
                {
                    command.CommandText = "PR_Doctor_UpdateByPK";
                    command.Parameters.AddWithValue("@DoctorID", SqlDbType.Int).Value = doctorClass.DoctorID;
                    TempData["Message"] = "Doctor updated successfully!";

                }

                command.Parameters.AddWithValue("@Name", SqlDbType.VarChar).Value = doctorClass.Name;
                command.Parameters.AddWithValue("@Phone", SqlDbType.VarChar).Value = doctorClass.Phone;
                command.Parameters.AddWithValue("@Email", SqlDbType.VarChar).Value = doctorClass.Email;
                command.Parameters.AddWithValue("@Qualification", SqlDbType.VarChar).Value = doctorClass.Qualification;
                command.Parameters.AddWithValue("@Specialization", SqlDbType.VarChar).Value = doctorClass.Specialization;
                command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = doctorClass.IsActive;
                command.Parameters.AddWithValue("@Created", SqlDbType.DateTime).Value = doctorClass.Created;
                command.Parameters.AddWithValue("@Modified", SqlDbType.DateTime).Value = doctorClass.Modified;
                command.Parameters.AddWithValue("@UserID", SqlDbType.Int).Value = doctorClass.UserID;

                command.ExecuteNonQuery();
                connection.Close();


                return RedirectToAction("DoctorList");

            }

            return View(doctorClass);
        }
        #endregion


        #region update
        public IActionResult DoctorUpdate(int DoctorID)
        {

            string connectionString = _configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "PR_Doctor_SelectByPK";
            command.Parameters.AddWithValue("@DoctorID", SqlDbType.Int).Value = DoctorID;
            SqlDataReader reader = command.ExecuteReader();
            DataTable table = new DataTable();
            table.Load(reader);
            DoctorClass model = new DoctorClass();
            foreach (DataRow dr in table.Rows)
            {
                model.DoctorID = Convert.ToInt32(dr["DoctorID"].ToString());
                model.Name = dr["Name"].ToString();
                model.Phone = dr["Phone"].ToString();
                model.Email = dr["Email"].ToString();
                model.Qualification = dr["Qualification"].ToString();
                model.Specialization = dr["Specialization"].ToString();
            }
            return View("DoctorAddEdit", model);
        }
        #endregion


        #region delete
        public IActionResult DoctorDelete(int DoctorID)
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {

                connection.Open();
                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "PR_Doctor_DeleteByPK";
                command.Parameters.AddWithValue("@DoctorID", SqlDbType.Int).Value = DoctorID;

                command.ExecuteNonQuery();
                TempData["Message"] = "Doctor deleted successfully!";
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    TempData["Error"] = "Cannot delete doctor. It is referenced by other data.";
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

            return RedirectToAction("DoctorList");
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
                command.CommandText = "PR_Doctor_SelectAll";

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
                                    "DoctorList.xlsx");
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error exporting data: " + ex.Message;
                return RedirectToAction("DoctorList");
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
                command.CommandText = "PR_Doctor_SelectAll";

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

                return File(csvBytes, "text/csv", "DoctorList.csv");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error exporting to CSV: " + ex.Message;
                return RedirectToAction("DoctorList");
            }
        }

        #endregion

    }
}


