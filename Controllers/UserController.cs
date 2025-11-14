using HMS.Helpers;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using HMS.Models;
using System.Reflection;
using System.Reflection.PortableExecutable;
using ClosedXML.Excel;
using System.IO;
namespace HMS.Controllers
{
    
    public class UserController : Controller
    {

        private IConfiguration _configuration;

        public UserController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public IActionResult Index()
        {
            return View();
        }

        #region  List 

        public IActionResult UserList()
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand command = connection.CreateCommand();
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "PR_User_SelectAll";
            SqlDataReader reader = command.ExecuteReader();

            DataTable table = new DataTable();
            table.Load(reader);

            return View(table);
        }
        #endregion


        #region Update
        [HttpGet]
        public IActionResult UserAddEdit(string UserID)
        {
            if (string.IsNullOrEmpty(UserID))
                return View("UserAddEdit", new UserClass());

            // Decrypt ID
            int id = Convert.ToInt32(UrlEncryptor.Decrypt(UserID));

            // Get user from DB
            UserClass model = GetUserById(id);

            if (model == null)
                return NotFound();

            return View("UserAddEdit", model); // pass model to form
        }


        private UserClass GetUserById(int userId)
        {
            string connectionString = _configuration.GetConnectionString("ConnectionString");
            using SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();

            using SqlCommand cmd = new SqlCommand("PR_User_SelectByPK", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", userId);
            SqlDataReader reader = cmd.ExecuteReader();

            UserClass model = null;
            if (reader.Read())
            {
                model = new UserClass();
                model.UserID = reader["UserID"] != DBNull.Value ? Convert.ToInt32(reader["UserID"]) : 0;
                model.UserName = reader["UserName"].ToString();
                model.Password = reader["Password"].ToString();
                model.Email = reader["Email"].ToString();
                model.MobileNo = reader["MobileNo"].ToString();
                model.Created = reader["Created"] != DBNull.Value ? Convert.ToDateTime(reader["Created"]) : DateTime.Now;
                model.Modified = reader["Modified"] != DBNull.Value ? Convert.ToDateTime(reader["Modified"]) : DateTime.Now;
                model.IsActive = reader["IsActive"] != DBNull.Value ? Convert.ToBoolean(reader["IsActive"]) : true;
            }
            return model;
        }
        #endregion


        #region Add/Edit
        [HttpPost]
        public IActionResult UserAddEdit(UserClass userClass)
        {
            if (ModelState.IsValid)
            {
                userClass.IsActive = true; // default value
                userClass.Created = DateTime.Now;
                userClass.Modified = DateTime.Now;

                string connectionString = _configuration.GetConnectionString("ConnectionString");
                SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();

                SqlCommand command = connection.CreateCommand();
                command.CommandType = CommandType.StoredProcedure;

                if (userClass.UserID == null)
                {
                    command.CommandText = "PR_User_Insert";
                    TempData["Message"] = "User added successfully!";

                }
                else
                {
                    command.CommandText = "PR_User_UpdateByPK";
                    command.Parameters.AddWithValue("@UserID", SqlDbType.Int).Value = userClass.UserID;
                    TempData["Message"] = "User updated successfully!";
                }
                command.Parameters.AddWithValue("@UserName", SqlDbType.VarChar).Value = userClass.UserName;
                command.Parameters.AddWithValue("@Password", SqlDbType.VarChar).Value = userClass.Password;
                command.Parameters.AddWithValue("@Email", SqlDbType.VarChar).Value = userClass.Email;
                command.Parameters.AddWithValue("@MobileNo", SqlDbType.VarChar).Value = userClass.MobileNo;
                command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = userClass.IsActive;
                command.Parameters.AddWithValue("@Created", SqlDbType.DateTime).Value = userClass.Created;
                command.Parameters.AddWithValue("@Modified", SqlDbType.DateTime).Value = userClass.Modified;

                command.ExecuteNonQuery();
                return RedirectToAction("UserList");
            }
            return View(new UserClass());
        }


        //public IActionResult UserAddEdit(UserClass userClass)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        userClass.IsActive = true;
        //        userClass.Modified = DateTime.Now;

        //        string connectionString = _configuration.GetConnectionString("ConnectionString");
        //        using SqlConnection connection = new SqlConnection(connectionString);
        //        connection.Open();

        //        using SqlCommand command = connection.CreateCommand();
        //        command.CommandType = CommandType.StoredProcedure;

        //        if (userClass.UserID == 0) // new user
        //        {
        //            command.CommandText = "PR_User_Insert";
        //            userClass.Created = DateTime.Now;
        //            TempData["Message"] = "User added successfully!";
        //        }
        //        else // update existing
        //        {
        //            command.CommandText = "PR_User_UpdateByPK";
        //            command.Parameters.AddWithValue("@UserID", userClass.UserID); 
        //            TempData["Message"] = "User updated successfully!";
        //        }

        //        command.Parameters.AddWithValue("@UserName", userClass.UserName);
        //        command.Parameters.AddWithValue("@Password", userClass.Password);
        //        command.Parameters.AddWithValue("@Email", userClass.Email);
        //        command.Parameters.AddWithValue("@MobileNo", userClass.MobileNo);
        //        command.Parameters.AddWithValue("@IsActive", userClass.IsActive);
        //        command.Parameters.AddWithValue("@Created", DateTime.Now);
        //        command.Parameters.AddWithValue("@Modified", DateTime.Now);



        //        command.ExecuteNonQuery();

        //        return RedirectToAction("UserList");
        //    }

        //    return View(userClass); 
        //}
        #endregion


        #region Delete
        public IActionResult UserDelete(string UserID)
        {
            string decryptedUserID = UrlEncryptor.Decrypt(UserID);
            int actualUserID = Convert.ToInt32(decryptedUserID);

            string connectionString = _configuration.GetConnectionString("ConnectionString");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand command = connection.CreateCommand();
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = "PR_User_DeleteByPK";
                    command.Parameters.AddWithValue("@UserID", actualUserID);

                    command.ExecuteNonQuery();
                    TempData["Message"] = "User deleted successfully!";
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 547)
                    {
                        TempData["Error"] = "Cannot delete user. It is referenced by other data.";
                    }
                    else
                    {
                        TempData["Error"] = "Error: " + ex.Message;
                    }
                }
            }

            return RedirectToAction("UserList");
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
                command.CommandText = "PR_User_SelectAll";

                SqlDataReader reader = command.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);

                // Create Excel file using ClosedXML
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "Users");

                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);
                        stream.Position = 0;

                        return File(stream.ToArray(),
                                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                    "UserList.xlsx");
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error exporting data: " + ex.Message;
                return RedirectToAction("UserList");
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
                command.CommandText = "PR_User_SelectAll";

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

                return File(csvBytes, "text/csv", "UserList.csv");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error exporting to CSV: " + ex.Message;
                return RedirectToAction("UserList");
            }
        }

        #endregion


        #region selected delete
        [HttpPost]
        public IActionResult DeleteSelected([FromBody] List<string> encryptedIds)
        {
            if (encryptedIds == null || encryptedIds.Count == 0)
                return BadRequest("No IDs received.");

            string connStr = _configuration.GetConnectionString("ConnectionString");
            using SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            foreach (var encId in encryptedIds)
            {
                int id = Convert.ToInt32(UrlEncryptor.Decrypt(encId));
                using SqlCommand cmd = conn.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "PR_User_DeleteByPK";
                cmd.Parameters.AddWithValue("@UserID", id);
                cmd.ExecuteNonQuery();
            }

            TempData["SuccessMessage"] = $"Total {encryptedIds.Count} record(s) deleted successfully.";
            return Ok(new { deletedCount = encryptedIds.Count });
        }

        #endregion





    }

}

