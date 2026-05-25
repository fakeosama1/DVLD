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
  public static class clsDriversDataAccess
    {
        public static DataTable GetAllDrivers()
        {
            DataTable dt = new DataTable();
            string query = "select * from Drivers_View ";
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
        public static int AddNewDriver(int PersonID, int CreatedByUserID) { 
        
            int newDriverID = -1;
            string query= "INSERT INTO [dbo].[Drivers]           ([PersonID]           ,[CreatedByUserID],[CreatedDate])     VALUES           (@PersonID           ,@CreatedByUserID,@CreatedDate); SELECT SCOPE_IDENTITY();";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
            try
            {
                connection.Open();
                object result=command.ExecuteScalar();
                if(result != null && int.TryParse(result.ToString(), out int insertedID)){
                    newDriverID = insertedID;
                }

            
            }
            catch (Exception ex)
            {
                // هنا ممكن تطبع أو تسجل الخطأ
                Console.WriteLine(ex.Message);
                newDriverID = -1;
            }
            finally
            {
                connection.Close();
            }
            return newDriverID;

        }
        public static bool FindDriverID(int PersonID,ref int DriverID)
        {
            bool isFound = false;
            string query = "select DriverID from Drivers where PersonID=@PersonID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID); // replace with actual value
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                
                if(reader.Read())
                {
                    isFound = true;
                    DriverID = Convert.ToInt32(reader["DriverID"]);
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
        public static bool Find(int DriverID,ref int PersonID,ref int CurrentUserID,ref DateTime CreatedDate)
        {
            bool isFound = false;
            string query = "select * from Drivers where DriverID=@DriverID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DriverID", DriverID); // replace with actual value
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    PersonID = Convert.ToInt32(reader["PersonID"]);
                    CurrentUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                    CreatedDate = Convert.ToDateTime(reader["CreatedDate"]);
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
        public static bool IsDriverExist(int PersonID)
        {
            bool isExist = false;
            string query = "select found=1 from Drivers where PersonID=@PersonID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID); // replace with actual value
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                isExist = result != null;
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
        

    }
}
