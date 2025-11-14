using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using HMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace HMS.Controllers
{
    [CheckAccess]
    public class AppointmentController : Controller
    {
        private readonly IConfiguration _configuration;
        public AppointmentController(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        #region DropDown
        private void FillDropdowns(Appointmentclass model)
        {
            string connStr = _configuration.GetConnectionString("ConnectionString");
            using (SqlConnection conn = new(connStr))
            {
                conn.Open();

                // Doctor Dropdown
                using (SqlCommand cmd = new("PR_Doctor_SelectAllForDropdown", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        model.DoctorList.Add(new SelectListItem
                        {
                            Value = dr["DoctorID"].ToString(),
                            Text = dr["Name"].ToString()
                        });
                    }
                    dr.Close();
                }

                // Patient Dropdown
                using (SqlCommand cmd = new("PR_Patient_SelectAllForDropdown", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        model.PatientList.Add(new SelectListItem
                        {
                            Value = dr["PatientID"].ToString(),
                            Text = dr["PatientName"].ToString()
                        });
                    }
                    dr.Close();
                }

                // User Dropdown
                using (SqlCommand cmd = new("PR_User_SelectAllForDropdown", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        model.UserList.Add(new SelectListItem
                        {
                            Value = dr["UserID"].ToString(),
                            Text = dr["UserName"].ToString()
                        });
                    }
                    dr.Close();
                }
            }
        }
        #endregion


        #region List
        //public IActionResult AppointmentList()
        //{
        //    DataTable dt = new();
        //    string connStr = _configuration.GetConnectionString("ConnectionString");
        //    using (SqlConnection conn = new(connStr))
        //    {
        //        conn.Open();
        //        SqlCommand cmd = new("PR_Appointment_SelectAll", conn);
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        SqlDataAdapter da = new(cmd);
        //        da.Fill(dt);
        //    }
        //    return View(dt);
        //}
        //public IActionResult AppointmentList(string Name = "", string PatientName = "")
        //{
        //    DataTable dt = new DataTable();
        //    string connStr = _configuration.GetConnectionString("ConnectionString");

        //    using (SqlConnection conn = new SqlConnection(connStr))
        //    {
        //        conn.Open();
        //        using (SqlCommand cmd = new SqlCommand("PR_Appointment_SelectAll", conn))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.Add("@Name", SqlDbType.VarChar).Value = Name ?? "";
        //            cmd.Parameters.Add("@PatientName", SqlDbType.VarChar).Value = PatientName ?? "";

        //            SqlDataAdapter da = new SqlDataAdapter(cmd);
        //            da.Fill(dt);
        //        }
        //    }

        //    ViewBag.DoctorName = Name;
        //    ViewBag.PatientName = PatientName;

        //    return View(dt);
        //}
        [HttpGet]
        public IActionResult AppointmentList(string Name = "", string PatientName = "", DateTime? AppointmentDate = null)
        {
            DataTable dt = new DataTable();
            string connStr = _configuration.GetConnectionString("ConnectionString");

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("PR_Appointment_SelectAll", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@Name", SqlDbType.VarChar).Value = Name ?? "";
                    cmd.Parameters.Add("@PatientName", SqlDbType.VarChar).Value = PatientName ?? "";
                    cmd.Parameters.Add("@AppointmentDate", SqlDbType.Date).Value = (object)AppointmentDate ?? DBNull.Value;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            ViewBag.DoctorName = Name;
            ViewBag.PatientName = PatientName;
            ViewBag.AppointmentDate = AppointmentDate?.ToString("yyyy-MM-dd");

            return View(dt);
        }



        #endregion


        #region AddEdit
        public IActionResult AppointmentAddEdit(int? AppointmentID)
        {
            Appointmentclass model = new();

            if (AppointmentID != null)
            {
                string connStr = _configuration.GetConnectionString("ConnectionString");
                using (SqlConnection conn = new(connStr))
                {
                    conn.Open();
                    SqlCommand cmd = new("PR_Appointment_SelectAll", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new(cmd);
                    DataTable dt = new();
                    da.Fill(dt);

                    DataRow[] dr = dt.Select("AppointmentID=" + AppointmentID);
                    if (dr.Length > 0)
                    {
                        model.AppointmentID = Convert.ToInt32(dr[0]["AppointmentID"]);
                        model.DoctorID = Convert.ToInt32(dr[0]["DoctorID"]);
                        model.PatientID = Convert.ToInt32(dr[0]["PatientID"]);
                        model.UserID = Convert.ToInt32(dr[0]["UserID"]);
                        model.AppointmentDate = Convert.ToDateTime(dr[0]["AppointmentDate"]);
                        model.AppointmentStatus = dr[0]["AppointmentStatus"].ToString();
                        model.Description = dr[0]["Description"].ToString();
                        model.SpecialRemarks = dr[0]["SpecialRemarks"].ToString();
                        model.TotalConsultedAmount = Convert.ToDecimal(dr[0]["TotalConsultedAmount"]);
                    }
                    else
                    {
                        TempData["Error"] = "Appointment not found!";
                    }
                }
            }

            FillDropdowns(model);
            return View(model);
        }

        #endregion


        #region Save

        [HttpPost]
        public IActionResult AppointmentSave(Appointmentclass model)
        {
            if (!ModelState.IsValid)
            {
                FillDropdowns(model);
                TempData["Error"] = "Please fill all required fields.";
                return View("AppointmentAddEdit", model);
            }

            string connStr = _configuration.GetConnectionString("ConnectionString");
            using (SqlConnection conn = new(connStr))
            {
                conn.Open();
                using (SqlCommand cmd = (model.AppointmentID == 0)
                       ? new SqlCommand("PR_Appointment_Insert", conn)
                       : new SqlCommand("PR_Appointment_UpdateByPK", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (model.AppointmentID != 0)
                        cmd.Parameters.Add("@AppointmentID", SqlDbType.Int).Value = model.AppointmentID;

                    cmd.Parameters.Add("@DoctorID", SqlDbType.Int).Value = model.DoctorID;
                    cmd.Parameters.Add("@PatientID", SqlDbType.Int).Value = model.PatientID;
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = model.UserID;
                    cmd.Parameters.Add("@AppointmentDate", SqlDbType.DateTime).Value = model.AppointmentDate;
                    cmd.Parameters.Add("@AppointmentStatus", SqlDbType.NVarChar, 50).Value = (model.AppointmentStatus ?? "");
                    cmd.Parameters.Add("@Description", SqlDbType.NVarChar, -1).Value = (model.Description ?? "");
                    cmd.Parameters.Add("@SpecialRemarks", SqlDbType.NVarChar, -1).Value = (model.SpecialRemarks ?? "");
                    cmd.Parameters.Add("@Created", SqlDbType.DateTime).Value = DateTime.Now;
                    cmd.Parameters.Add("@Modified", SqlDbType.DateTime).Value = DateTime.Now;

                    var pamt = new SqlParameter("@TotalConsultedAmount", SqlDbType.Decimal)
                    {
                        Precision = 18,
                        Scale = 2,
                        Value = model.TotalConsultedAmount
                    };
                    cmd.Parameters.Add(pamt);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        if (model.AppointmentID == 0)
                            TempData["Success"] = "Appointment added successfully!";
                        else
                            TempData["Success"] = "Appointment updated successfully!";
                    }
                    catch (Exception ex)
                    {
                        TempData["Error"] = "Error: " + ex.Message;
                        FillDropdowns(model);
                        return View("AppointmentAddEdit", model);
                    }
                }
            }
            return RedirectToAction("AppointmentList");
        }


        #endregion


       
        #region Delete
        public IActionResult AppointmentDelete(int AppointmentID)
        {
            string connStr = _configuration.GetConnectionString("ConnectionString");

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("PR_Appointment_DeleteByPK", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AppointmentID", AppointmentID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            TempData["Success"] = "Appointment deleted successfully!";
            return RedirectToAction("AppointmentList");
        }

        #endregion


        #region Dashboard
        public IActionResult Index()
        {
            var model = new AppointmentDashboardViewModel();
            string connectionString = _configuration.GetConnectionString("ConnectionString");

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // 1) Total Appointments
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Appointment", conn))
                {
                    model.TotalAppointments = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // 2) Upcoming Appointments (future dates)
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Appointment WHERE AppointmentDate >= GETDATE() AND AppointmentStatus = 'Scheduled'", conn))
                {
                    model.Upcoming = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // 3) Completed Appointments
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Appointment WHERE AppointmentStatus = 'Completed'", conn))
                {
                    model.Completed= Convert.ToInt32(cmd.ExecuteScalar());
                }

                // 4) Cancelled Appointments
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Appointment WHERE AppointmentStatus = 'Cancelled'", conn))
                {
                    model.Cancelled = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // 5) Recent Appointments - TOP 5
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT TOP 5 a.AppointmentID, d.Name, p.PatientName, a.AppointmentDate, a.AppointmentStatus
              FROM Appointment a
              INNER JOIN Doctor d ON a.DoctorID = d.DoctorID
              INNER JOIN Patient p ON a.PatientID = p.PatientID
              ORDER BY a.AppointmentDate DESC", conn))
                {
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            model.RecentAppointments.Add(new RecentAppointment
                            {
                                AppointmentID = rdr["AppointmentID"] != DBNull.Value ? Convert.ToInt32(rdr["AppointmentID"]) : 0,
                                Name = rdr["Name"]?.ToString() ?? "",
                                PatientName = rdr["PatientName"]?.ToString() ?? "",
                                AppointmentDate = rdr["AppointmentDate"] != DBNull.Value ? Convert.ToDateTime(rdr["AppointmentDate"]) : DateTime.MinValue,
                                Status = rdr["AppointmentStatus"]?.ToString() ?? ""
                            });
                        }
                    }
                }

                conn.Close();
            }

            return View(model);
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
                command.CommandText = "PR_Appointment_SelectAll";

                SqlDataReader reader = command.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);

                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "Appointments");

                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);
                        stream.Position = 0;

                        return File(stream.ToArray(),
                                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                    "AppointmentList.xlsx");
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error exporting data: " + ex.Message;
                return RedirectToAction("AppointmentList");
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
                command.CommandText = "PR_Appointment_SelectAll";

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
                        cell = cell.Replace("\"", "\"\""); // escape quotes
                        sw.Write($"\"{cell}\""); // wrap in quotes

                        if (i < dt.Columns.Count - 1)
                            sw.Write(",");
                    }
                    sw.Write(sw.NewLine);
                }

                byte[] csvBytes = System.Text.Encoding.UTF8.GetBytes(sw.ToString());

                return File(csvBytes, "text/csv", "AppointmentList.csv");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error exporting to CSV: " + ex.Message;
                return RedirectToAction("AppointmentList");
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
                cmd.CommandText = "PR_Appointment_DeleteByPK";
                cmd.Parameters.AddWithValue("@AppointmentID", id);
                cmd.ExecuteNonQuery();
            }

            TempData["SuccessMessage"] = $"Total {ids.Count} records deleted successfully.";

            return Ok(new { deletedCount = ids.Count });
        }

        #endregion



    }
}