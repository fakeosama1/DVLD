using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public static class clsTestTypeDataAccess
    {
        public static DataTable GetAllTestType()
        {
            DataTable dt = new DataTable();
            string query = "select * from TestTypes";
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
                dt = null;
                Console.WriteLine("Error: " + ex.Message);

            }
            finally
            {
                connection.Close();

            }
            return dt;
        }
        public static bool Find(int TestTypeID,ref string TestTypeTitle,ref string TestTypeDescription,ref decimal TestTypeFees)
        {
            bool found = false;
            string query = "select * from TestTypes where TestTypeID=@TestTypeID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID); // replace with actual value
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read()) {
                    TestTypeTitle = reader["TestTypeTitle"].ToString();
                    TestTypeDescription = reader["TestTypeDescription"].ToString();
                    TestTypeFees = Convert.ToDecimal(reader["TestTypeFees"]);
                    found = true;


                }
                else
                {
                    found = false;
                }

                reader.Close();

            }
            catch (Exception ex)
            {
                found = false;
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return found;

        }
        public static bool UpdateTestType(int TestTypeID,  string TestTypeTitle,  string TestTypeDescription,  decimal TestTypeFees)
        {
            int rowsaffected = 0;
            string query = "update TestTypes set TestTypeTitle=@TestTypeTitle, TestTypeDescription=@TestTypeDescription, TestTypeFees=@TestTypeFees where TestTypeID=@TestTypeID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@TestTypeTitle", TestTypeTitle);
            command.Parameters.AddWithValue("@TestTypeDescription", TestTypeDescription);
            command.Parameters.AddWithValue("@TestTypeFees", TestTypeFees);
            try
            {
                connection.Open();
                rowsaffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                rowsaffected = 0;
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return (rowsaffected != 0);

        }
    }
}
