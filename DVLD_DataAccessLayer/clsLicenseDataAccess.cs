using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public static class clsLicenseDataAccess
    {
        public static DataTable GetTheDriverLicenses(int PersonID)
        {
            DataTable dt = new DataTable();
            string query = "SELECT        Licenses.LicenseID, Licenses.ApplicationID, LicenseClasses.ClassName, Licenses.IssueDate, Licenses.ExpirationDate,Licenses.IsActive  FROM            Licenses INNER JOIN                      LicenseClasses ON Licenses.LicenseClass = LicenseClasses.LicenseClassID  INNER JOIN\r\n                         Drivers ON Licenses.DriverID = Drivers.DriverID  where Drivers.PersonID=@PersonID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID); // replace with actual value
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                else
                {
                    dt = null;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                // هنا ممكن تطبع أو تسجل الخطأ
                Console.WriteLine(ex.Message);
                dt = null;
            }
            finally
            {
                connection.Close();
            }
            return dt;

        }
        public static int AddNewLicense(int ApplicationID, int DriverID, int LicenseClass, DateTime IssueDate, DateTime ExpirationDate, decimal PaidFeed, string Notes, bool IsActive, byte IssueReason, short CreatedByUserID)
        {
            int NewLicenseID = -1;
            string query = "INSERT INTO Licenses (ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate,[Notes],[PaidFees], IsActive,[IssueReason],[CreatedByUserID]) VALUES (@ApplicationID, @DriverID, @LicenseClass, @IssueDate, @ExpirationDate,@Notes,@PaidFees, @IsActive,@IssueReason,@CreatedByUserID); SELECT SCOPE_IDENTITY();";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@LicenseClass", LicenseClass);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@PaidFees", PaidFeed);
            if (string.IsNullOrEmpty(Notes))
            {
                command.Parameters.AddWithValue("@Notes", DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue("@Notes", Notes);
            }
            command.Parameters.AddWithValue("@IssueReason", IssueReason);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    NewLicenseID = insertedID;
                }
            }
            catch (Exception ex)
            {
                // هنا ممكن تطبع أو تسجل الخطأ
                Console.WriteLine(ex.Message);
                NewLicenseID = -1;
            }
            finally
            {
                connection.Close();
            }
            return NewLicenseID;
        }
        public static bool DeactivateLicense(int LicenseID)
        {
            int rowsAffected = -1;
            string query = "UPDATE [dbo].Licenses   SET [IsActive] = 0     WHERE LicenseID=@LicenseID and IsActive=1";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                // هنا ممكن تطبع أو تسجل الخطأ
                Console.WriteLine(ex.Message);

            }
            finally
            {
                connection.Close();
            }
            return (rowsAffected > 0);
        }
        public static bool GetLicenseIDByApplcation(int ApplcationID,ref int LicenseID)
        {
            bool isFound = false;
            string query = "select LicenseID from Licenses where ApplicationID=@ApplicationID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplcationID); // replace with actual value
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    LicenseID = Convert.ToInt32(reader["LicenseID"]);
                    isFound = true;
                }
      
            }
            catch (Exception ex)
            {
                // هنا ممكن تطبع أو تسجل الخطأ
                Console.WriteLine(ex.Message);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }
        public static bool isLicenseDetained(int LicenseID)
        {
            bool isDetained = false;
            string query = "SELECT      found=1  \r\nFROM            DetainedLicenses INNER JOIN\r\n                         Licenses ON DetainedLicenses.LicenseID = Licenses.LicenseID\r\n\t\t\t\t\t\t where Licenses.LicenseID=@LicenseID and IsReleased=0";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID); // replace with actual value
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                isDetained = (result != null);
            }
            catch (Exception ex)
            {
                // هنا ممكن تطبع أو تسجل الخطأ
                Console.WriteLine(ex.Message);
                isDetained = false;
            }
            finally
            {
                connection.Close();
            }
            return isDetained;
        }
        public static bool FindByApplicationID(int ApplicationID, ref int LicenseID, ref int DriverID, ref int LicenseClass, ref DateTime IssueDate, ref DateTime ExpirationDate, ref decimal PaidFeed, ref string Notes, ref bool IsActive, ref byte IssueReason, ref short CreatedByUserID)
        {
            bool IsFound = false;
            string query = "select * from Licenses where ApplicationID=@ApplicationID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", LicenseID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {


                    IsFound = true;
                    ApplicationID = Convert.ToInt32(reader["LicenseID"]);
                    DriverID = Convert.ToInt32(reader["DriverID"]);
                    LicenseClass = Convert.ToInt32(reader["LicenseClass"]);
                    IssueDate = Convert.ToDateTime(reader["IssueDate"]);
                    ExpirationDate = Convert.ToDateTime(reader["ExpirationDate"]);
                    PaidFeed = Convert.ToDecimal(reader["PaidFees"]);
                    Notes = reader["Notes"] == DBNull.Value ? string.Empty : reader["Notes"].ToString();
                    IsActive = Convert.ToBoolean(reader["IsActive"]);
                    IssueReason = Convert.ToByte(reader["IssueReason"]);
                    CreatedByUserID = Convert.ToInt16(reader["CreatedByUserID"]);


                }
                reader.Close();

            }
            catch (Exception ex)
            {
                // هنا ممكن تطبع أو تسجل الخطأ
                Console.WriteLine(ex.Message);
                IsFound = false;
            }
            finally
            {
                connection.Close();
            }
            return IsFound;



        }
        public static bool Find(int LicenseID, ref int ApplicationID, ref int DriverID, ref int LicenseClass, ref DateTime IssueDate, ref DateTime ExpirationDate, ref decimal PaidFeed, ref string Notes, ref bool IsActive, ref byte IssueReason, ref short CreatedByUserID)
        {
            bool IsFound = false;
            string query = "select * from Licenses where LicenseID=@LicenseID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read()) {
                

                    IsFound = true;
                    ApplicationID = Convert.ToInt32(reader["ApplicationID"]);
                    DriverID = Convert.ToInt32(reader["DriverID"]);
                    LicenseClass = Convert.ToInt32(reader["LicenseClass"]);
                    IssueDate = Convert.ToDateTime(reader["IssueDate"]);
                    ExpirationDate = Convert.ToDateTime(reader["ExpirationDate"]);
                    PaidFeed = Convert.ToDecimal(reader["PaidFees"]);
                    Notes = reader["Notes"] == DBNull.Value ? string.Empty : reader["Notes"].ToString();
                    IsActive = Convert.ToBoolean(reader["IsActive"]);
                    IssueReason = Convert.ToByte(reader["IssueReason"]);
                    CreatedByUserID = Convert.ToInt16(reader["CreatedByUserID"]);


                }
                reader.Close();

            }
            catch (Exception ex)
            {
                // هنا ممكن تطبع أو تسجل الخطأ
                Console.WriteLine(ex.Message);
                IsFound = false;
            }
            finally
            {
                connection.Close();
            }
            return IsFound;

        }
        public static bool isLicenseExist(int ApplicationID)
        {
            bool isExist = false;
            string query = "select * from Licenses where ApplicationID=@ApplicationID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID); // replace with actual value
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                isExist = (result != null);
            }
            catch (Exception ex)
            {
                // هنا ممكن تطبع أو تسجل الخطأ
                Console.WriteLine(ex.Message);
                isExist = false;
            }
            finally
            {
                connection.Close();
            }
            return isExist;






        }
        public static bool isLicenseExistByPersonID(int PersonID,int ClassID)
        {
            bool isExist = false;
            string query = "SELECT         found=1\r\nFROM            Licenses INNER JOIN\r\n                         Drivers ON Licenses.DriverID = Drivers.DriverID\r\n\t\t\t\t\t\t where Drivers.PersonID=@PersonID and Licenses.LicenseClass=@LicenseClass";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID); // replace with actual value
            command.Parameters.AddWithValue("@LicenseClass", ClassID); // replace with actual value
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                isExist = (result != null);

            }
            catch (Exception ex)
            {
                // هنا ممكن تطبع أو تسجل الخطأ
                Console.WriteLine(ex.Message);
                isExist = false;
            }
            finally
            {
                connection.Close();
            }
            return isExist;
        }
        public static bool IsLicenseActive(int LicenseID)
        {
            bool isActive = false;
            string query = " select found=1 from Licenses where LicenseID=@LicenseID and IsActive=1 ";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID); // replace with actual value
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                isActive = (result != null);
            }
            catch (Exception ex)
            {
                // هنا ممكن تطبع أو تسجل الخطأ
                Console.WriteLine(ex.Message);
                isActive = false;
            }
            finally
            {
                connection.Close();
            }
            return isActive;
        }
        public static bool IsLicenseNotClass3(int LicenseID)
        {
            bool isFound = false;
            string query = "select found=1 from Licenses where LicenseID=@LicenseID and LicenseClass!=3";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID); // replace with actual value
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                isFound = (result != null);
            }
            catch (Exception ex)
            {
                // هنا ممكن تطبع أو تسجل الخطأ
                Console.WriteLine(ex.Message);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }
        public static bool IsLicenseExpired(int LicenseID) { 
        bool isExpired = false;
            string query = "   select * from Licenses where LicenseID=@LicenseID and ExpirationDate>GETDATE();";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID); // replace with actual value
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                isExpired = (result == null);
            }
            catch (Exception ex)
            {
                // هنا ممكن تطبع أو تسجل الخطأ
                Console.WriteLine(ex.Message);
                isExpired = false;
            }
            finally
            {
                connection.Close();
            }
            return isExpired;   



        }
    }
}
