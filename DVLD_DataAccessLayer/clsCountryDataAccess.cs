using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
  public static  class clsCountryDataAccess
    {
        public static DataTable GetAllCountries()
        {
            DataTable dt = new DataTable();
            string Query = "SELECT CountryID, CountryName FROM Countries";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(Query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if(reader.HasRows)
                {
                    dt.Load(reader);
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
        public static bool Find(int CountryID,ref string CountryName)
        {
          bool IsFound=false;
            string Query = "Select CountryName from Countries where CountryID=@CountryID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@CountryID", CountryID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    CountryName = reader["CountryName"].ToString();
                }

                else
                {
                    IsFound = false;
                    CountryName = string.Empty;
                }
                reader.Close();
            }
            catch
            {
                IsFound = false;
            }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }
     public static bool Find(string CountryName,ref int CountryID)
        {
            bool IsFound = false;
            string Query = "Select CountryID from Countries where CountryName=@CountryName";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@CountryName", CountryName);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    CountryID = Convert.ToInt32(reader["CountryID"]);
                }
                else
                {
                    IsFound = false;
                    CountryID = -1;
                }
                reader.Close();
            }
            catch
            {
                IsFound = false;
                CountryID = -1;
            }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }
    }
}
