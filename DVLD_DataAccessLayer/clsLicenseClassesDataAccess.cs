using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public static class clsLicenseClassesDataAccess
    {
        public static DataTable GetAllLicenseClassees()
        {
            DataTable dataTable = new DataTable();
            string query = "select LicenseClasses.LicenseClassID,LicenseClasses.ClassName from LicenseClasses";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    dataTable.Load(reader);
                }
                else
                {
                    dataTable = null;
                }
                reader.Close();

            }
            catch (Exception ex)
            {
                dataTable = null;
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return dataTable;

        }
        public static bool IsAgeValid(int LicenseClassID,int Age)
        {
            bool isValid = false;
            string query = "select found=1 from LicenseClasses \r\nwhere LicenseClassID=@LicenseClassID and MinimumAllowedAge<=@Age";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID); // replace with actual value
            command.Parameters.AddWithValue("@Age", Age); // replace with actual value
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                isValid = result != null;
              
            }
            catch (Exception ex)
            {
                isValid = false;
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return isValid;
        }
        public static bool Find(int LicenseClassID, ref string ClassName, ref int MinimumAllowedAge,ref string ClassDescription,ref int DefaultValidityLength,ref decimal ClassFees)
        {
            bool isFound = false;
            string query = "select * from LicenseClasses where LicenseClassID=@LicenseClassID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID); // replace with actual value
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    ClassName = reader["ClassName"].ToString();
                    MinimumAllowedAge = Convert.ToInt32(reader["MinimumAllowedAge"]);
                    ClassDescription = reader["ClassDescription"].ToString();
                    DefaultValidityLength = Convert.ToInt32(reader["DefaultValidityLength"]);
                    ClassFees = Convert.ToDecimal(reader["ClassFees"]);
                    isFound = true;

                }
                reader.Close();

            }
            catch (Exception ex)
            {
                isFound = false;
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return isFound;

        }



    }
}
