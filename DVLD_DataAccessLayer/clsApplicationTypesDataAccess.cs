using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public static class clsApplicationTypesDataAccess
    {
        public static DataTable GetAllApplicationTypes()
        {
            DataTable dt = new DataTable();
            string query = "select * from ApplicationTypes ";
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
            catch
            {
                dt = null;
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
        public static bool Find(int ApplicationTypeID, ref decimal ApplicationFees, ref string ApplicationTypeTitle)
        {
       bool isFound = false;
            string query = "select * from ApplicationTypes where ApplicationTypeID=@ApplicationTypeID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    ApplicationFees = Convert.ToDecimal(reader["ApplicationFees"]);
                    ApplicationTypeTitle = reader["ApplicationTypeTitle"].ToString();
                    isFound= true;
                }
                else
                {
                    isFound= false;
                }
                reader.Close();
            }
             catch (Exception ex)
            {
                // هنا ممكن تطبع أو تسجل الخطأ
                Console.WriteLine(ex.Message);
                isFound= false;
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }
        public static bool Find(int ApplicationTypeID, ref decimal ApplicationFees)
        {
            bool isFound = false;
            string query = "select * from ApplicationFees where ApplicationTypeID=@ApplicationTypeID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    ApplicationFees = Convert.ToDecimal(reader["ApplicationFees"]);
                   
                    isFound = true;
                }
                else
                {
                    isFound = false;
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
        public static bool UpdateApplicationTypes(int ApplicationID, decimal ApplicationFees, string ApplicationTypeTitle)
        {
            int rowsAffected = 0;
            string query = "Update ApplicationTypes set [ApplicationFees]=@ApplicationFees,ApplicationTypeTitle=@ApplicationTypeTitle where ApplicationTypeID=@ApplicationTypeID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationID);
            command.Parameters.AddWithValue("@ApplicationFees", ApplicationFees);
            command.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTypeTitle);
            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                // هنا ممكن تطبع أو تسجل الخطأ
                Console.WriteLine(ex.Message);
                rowsAffected = -1;
            }
            finally
            {
                connection.Close();
            }
            return rowsAffected > 0;

        }
    }
}