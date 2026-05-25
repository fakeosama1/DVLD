using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
   public  static class clsDetainedLicenseDataAccess
    {
        public static DataTable GetAllDetainedLicenses()
        {
            DataTable dt = new DataTable();
            string query = "select * from DetainedLicenses_View";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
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
        public static bool Find(int LicenseID, ref int DetainID, ref DateTime DetainDate, ref decimal FineFees, ref int CreatedByUserID, ref bool IsReleased)
        {
            bool isFound = false;
            string query = "select  DetainID,LicenseID,DetainDate,FineFees,CreatedByUserID,IsReleased from DetainedLicenses\r\nwhere LicenseID=@LicenseID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                
                    if (reader.Read())
                    {
                        DetainID = Convert.ToInt32(reader["DetainID"]);
                    LicenseID = Convert.ToInt32(reader["LicenseID"]);
                    DetainDate = Convert.ToDateTime(reader["DetainDate"]);
                    FineFees =  Convert.ToDecimal(reader["FineFees"]);
                    CreatedByUserID = Convert.ToInt16(reader["CreatedByUserID"]);
                    IsReleased =Convert.ToBoolean(reader["IsReleased"]);
                    isFound = true;
                    }
              
                reader.Close();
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
        public static  int  AddNewDetainedLicense(int LicenseID,DateTime DetainDate,decimal FineFees ,short CreatedByUserID,bool IsReleased)
        {
            int newDetainedLicenseID = -1;
            string query= "INSERT INTO [dbo].[DetainedLicenses]           ([LicenseID]           ,[DetainDate]           ,[FineFees]           ,[CreatedByUserID]                 ,[IsReleased])     VALUES           (@LicenseID           ,@DetainDate           ,@FineFees           ,@CreatedByUserID                ,@IsReleased); SELECT SCOPE_IDENTITY();";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);
            command.Parameters.AddWithValue("@DetainDate", DetainDate);
            command.Parameters.AddWithValue("@FineFees", FineFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@IsReleased", IsReleased);
       
            try {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    newDetainedLicenseID = insertedID;
                }




            }
            catch (Exception ex)
            {
                // هنا ممكن تطبع أو تسجل الخطأ
                Console.WriteLine(ex.Message);
                newDetainedLicenseID = -1;
            }
            finally
            {
                connection.Close();
            }
            return newDetainedLicenseID;
        }
        public static bool RelaseDetainedLicense(int DetainedLicenseID, DateTime ReleaseDate, short ReleasedByUserID,int ReleaseApplicationID) {
            bool isSuccess = false;
            string query  = "UPDATE [dbo].[DetainedLicenses]   SET [IsReleased] = 1      ,[ReleaseDate] = @ReleaseDate      ,[ReleasedByUserID] = @ReleasedByUserID      ,[ReleaseApplicationID] = @ReleaseApplicationID WHERE DetainID=@DetainID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DetainID", DetainedLicenseID);
            command.Parameters.AddWithValue("@ReleaseDate", ReleaseDate);
            command.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUserID);
            command.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);
            try
            {
                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    isSuccess = true;
                }
            }
            catch (Exception ex)
            {
                // هنا ممكن تطبع أو تسجل الخطأ
                Console.WriteLine(ex.Message);
                isSuccess = false;
            }
            finally
            {
                connection.Close();
            }
            return isSuccess;






        }

    }
}
