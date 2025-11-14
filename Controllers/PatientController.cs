using System.Data.SqlClient;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using HMS.Models;
using NuGet.Protocol.Plugins;
using ClosedXML.Excel;

namespace HMS.Controllers
{
    public class PatientController : Controller
    {
        private IConfiguration _configuration;

        public PatientController(IConfiguration configuration)
        {
            _configuration = configuration; 
        }
        #region index
        public IActionResult Index()
        {
            var model = new PatientDashboardViewModel();

            string connectionString = _configuration.GetConnectionString("ConnectionString");
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Patient", conn))
                {
                    model.TotalPatients = Convert.ToInt32(cmd.ExecuteScalar());
                }

                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Patient WHERE IsActive = 1", conn))
                {
                    model.ActivePatients = Convert.ToInt32(cmd.ExecuteScalar());
                }

                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Patient WHERE IsActive = 0", conn))
                {
                    model.DischargedPatients = Convert.ToInt32(cmd.ExecuteScalar());
                }

                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Patient WHERE MONTH(Created) = MONTH(GETDATE()) AND YEAR(Created) = YEAR(GETDATE())",
                    conn))
                {
                    model.NewThisMonth = Convert.ToInt32(cmd.ExecuteScalar());
                }

                using (SqlCommand cmd = new SqlCommand(
                    "SELECT TOP 5 PatientID, PatientName, Gender, DateOfBirth, Created FROM Patient ORDER BY Created DESC",
                    conn))
                {
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            // Safe null checks
                            int patientId = rdr["PatientID"] != DBNull.Value ? Convert.ToInt32(rdr["PatientID"]) : 0;
                            string name = rdr["PatientName"] != DBNull.Value ? rdr["PatientName"].ToString() : "";
                            string gender = rdr["Gender"] != DBNull.Value ? rdr["Gender"].ToString() : "";
                            DateTime dob = rdr["DateOfBirth"] != DBNull.Value ? Convert.ToDateTime(rdr["DateOfBirth"]) : DateTime.MinValue;
                            DateTime created = rdr["Created"] != DBNull.Value ? Convert.ToDateTime(rdr["Created"]) : DateTime.MinValue;

                            
                            model.RecentPatients.Add(new RecentPatient
                            {
                                PatientID = patientId,
                                Name = name,
                                Gender = gender,
                                RegistrationDate = created
                            });
                        }
                    }
                }

                conn.Close();
            }

            return View(model);
        }
        #endregion


        #region list
        public IActionResult PatientList()
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "PR_Patient_SelectAll";
            SqlDataReader reader = command.ExecuteReader();

            DataTable table = new DataTable();
            table.Load(reader);

            return View(table);
        }
        #endregion


        #region Add
        public IActionResult PatientAddEdit(PatientClass patientClass)
        {
            if (ModelState.IsValid)
            {
                patientClass.IsActive = true; 
                patientClass.Created = DateTime.Now;
                patientClass.Modified = DateTime.Now;

                string connectionString = _configuration.GetConnectionString("ConnectionString");
                SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();
                patientClass.UserID = 1;

                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;

                if (patientClass.PatientID == null)
                {
                    command.CommandText = "PR_Patient_Insert";
                    TempData["Message"] = "Patient added successfully!";

                }

                else
                {
                    command.CommandText = "PR_Patient_UpdateByPK";
                    command.Parameters.AddWithValue("@PatientID", SqlDbType.Int).Value = patientClass.PatientID;
                    TempData["Message"] = "Patient updated successfully!";


                }
                command.Parameters.AddWithValue("@PatientName", SqlDbType.VarChar).Value = patientClass.PatientName;
                command.Parameters.AddWithValue("@DateOfBirth", SqlDbType.DateTime).Value = patientClass.DateOfBirth;
                command.Parameters.AddWithValue("@Gender", SqlDbType.VarChar).Value = patientClass.Gender;
                command.Parameters.AddWithValue("@Email", SqlDbType.VarChar).Value = patientClass.Email;
                command.Parameters.AddWithValue("@Phone", SqlDbType.VarChar).Value = patientClass.Phone;
                command.Parameters.AddWithValue("@Address", SqlDbType.VarChar).Value = patientClass.Address;
                command.Parameters.AddWithValue("@State", SqlDbType.VarChar).Value = patientClass.State;
                command.Parameters.AddWithValue("@City", SqlDbType.VarChar).Value = patientClass.City;
                command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = patientClass.IsActive;
                command.Parameters.AddWithValue("@Created", SqlDbType.DateTime).Value = patientClass.Created;
                command.Parameters.AddWithValue("@Modified", SqlDbType.DateTime).Value = patientClass.Modified;
                command.Parameters.AddWithValue("@UserID", SqlDbType.Int).Value = patientClass.UserID;


                command.ExecuteNonQuery();
                return RedirectToAction("PatientList");

            }
            return View( patientClass);
        }
        #endregion


        #region update
        public IActionResult PatientUpdate(int PatientID)
        {

            string connectionString = _configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "PR_Patient_SelectByPK";                                                   
            command.Parameters.AddWithValue("@PatientID", SqlDbType.Int).Value = PatientID;
            SqlDataReader reader = command.ExecuteReader();
            DataTable table = new DataTable();
            table.Load(reader);
            PatientClass model = new PatientClass();
            foreach (DataRow dr in table.Rows)
            {
                model.PatientID = Convert.ToInt32(dr["PatientID"].ToString());
                    model.PatientName = dr["PatientName"].ToString();
                model.DateOfBirth = Convert.ToDateTime(dr["DateOfBirth"]);
                model.Gender = dr["Gender"].ToString();
                model.Email = dr["Email"].ToString();
                model.Phone = dr["Phone"].ToString();
                model.Address = dr["Address"].ToString();
                model.City = dr["City"].ToString();
                model.State = dr["State"].ToString();
            }
            return View("PatientAddEdit", model);
        }
        #endregion


        #region delete
        public IActionResult PatientDelete(int PatientID)
        {



            string connectionString = _configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            try
            {
                connection.Open();

                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "PR_Patient_DeleteByPK";
                command.Parameters.AddWithValue("@PatientID", SqlDbType.Int).Value = PatientID;

                command.ExecuteNonQuery();
                TempData["Message"] = "Patient deleted successfully!";
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    TempData["Error"] = "Cannot delete patient. It is referenced by other data.";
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

            return RedirectToAction("PatientList");


        }
        #endregion


        #region Excel
        public IActionResult ExportToExcel()
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("ConnectionString");
                using SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();

                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "PR_Patient_SelectAll";

                SqlDataReader reader = command.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);

                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "Patients");

                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);
                        stream.Position = 0;

                        return File(stream.ToArray(),
                                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                    "PatientList.xlsx");
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error exporting data: " + ex.Message;
                return RedirectToAction("PatientList");
            }
        }
        #endregion


        #region csv
        public IActionResult ExportToCSV()
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("ConnectionString");
                using SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();

                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "PR_Patient_SelectAll";

                SqlDataReader reader = command.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);

                StringWriter sw = new StringWriter();

                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    sw.Write(dt.Columns[i]);
                    if (i < dt.Columns.Count - 1)
                        sw.Write(",");
                }
                sw.Write(sw.NewLine);

                foreach (DataRow row in dt.Rows)
                {
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        string cell = row[i].ToString();
                        cell = cell.Replace("\"", "\"\""); 
                        sw.Write($"\"{cell}\""); 

                        if (i < dt.Columns.Count - 1)
                            sw.Write(",");
                    }
                    sw.Write(sw.NewLine);
                }

                byte[] csvBytes = System.Text.Encoding.UTF8.GetBytes(sw.ToString());

                return File(csvBytes, "text/csv", "PatientList.csv");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error exporting to CSV: " + ex.Message;
                return RedirectToAction("PatientList");
            }
        }

        #endregion


        #region selected delete
        [HttpPost]
        public IActionResult DeleteSelected([FromBody] List<int> ids)
        {
            if (ids == null || ids.Count == 0)
                return BadRequest("No IDs received.");

            string connStr = _configuration.GetConnectionString("ConnectionString");
            using SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            foreach (var id in ids)
            {
                using SqlCommand cmd = conn.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "PR_Patient_DeleteByPK";
                cmd.Parameters.AddWithValue("@PatientID", id);
                cmd.ExecuteNonQuery();
            }

            TempData["SuccessMessage"] = $"Total {ids.Count} records deleted successfully.";

            return Ok(new { deletedCount = ids.Count });
        }

        #endregion


    }
}

