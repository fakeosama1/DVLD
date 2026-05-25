using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
   public static class clsLocalDrivingLicenseApplicationsDataAccess
    {
        public static DataTable GetAllLocalDrivingLicense()
        {
            DataTable dt = new DataTable();
            string query = "select * from LocalDrivingLicenseApplications_View ";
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
        public static bool DeleteLocalDrivingLicense(int LocalDrivingLicenseApplicationID)
        {
            int rowsAffected = 0;
            string query = "delete from LocalDrivingLicenseApplications      where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            try
            {
                connection.Open();
                 rowsAffected = command.ExecuteNonQuery();
             
            }
            catch (Exception ex)
            {
                rowsAffected = 0;
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return rowsAffected > 0;








        }
        public static bool UpdateLocalDrivingLicense(int LocalDrivingLicenseApplicationID, int ApplicationID, int LicenseClassID)
        {
            int rowsAffected = 0;
            string query = "update LocalDrivingLicenseApplications set ApplicationID=@ApplicationID,LicenseClassID=@LicenseClassID where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                rowsAffected = 0;
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return rowsAffected > 0;

        }

        public static int AddLocalDrivingLicense( int ApplicationID,int LicenseClassID)
        {
            string query= "insert into LocalDrivingLicenseApplications(ApplicationID,LicenseClassID) values(@ApplicationID,@LicenseClassID) ;SELECT SCOPE_IDENTITY();";
            int newLocalApplicationID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    newLocalApplicationID = insertedID;
                }

            }
            catch (Exception ex)
            {
                newLocalApplicationID = -1;
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return newLocalApplicationID;




        }
            public static bool Find(int LocalDrivingLicenseApplicationsID,ref int ApplicationID, ref int LicenseClassID)
        {
            bool isFound = false;
            string query= "select * from LocalDrivingLicenseApplications where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationsID);

            try {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    ApplicationID = Convert.ToInt32(reader["ApplicationID"]);
                    LicenseClassID = Convert.ToInt32(reader["LicenseClassID"]);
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
        public static bool IsLicenseClassExistByPerson(int ApplicationsPerson,int LicenseClass)
        {
            bool isExist = false;
            string query = "SELECT \r\n   found=1\r\nFROM LocalDrivingLicenseApplications AS ldla\r\nINNER JOIN Applications AS a \r\n    ON ldla.ApplicationID = a.ApplicationID\r\nINNER JOIN LicenseClasses AS lc \r\n    ON ldla.LicenseClassID = lc.LicenseClassID\r\nWHERE a.ApplicantPersonID = @ApplicationsPerson\r\n  AND lc.LicenseClassID = @LicenseClass\r\n  AND a.ApplicationStatus != 2;\r\n";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationsPerson", ApplicationsPerson); // replace with actual value
            command.Parameters.AddWithValue("@LicenseClass", LicenseClass); // replace with actual value

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                isExist = result != null;
             
            }
            catch (Exception ex)
            {
                isExist = false;
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return isExist;

        }
        public static bool IsLicenseClassExist(int LocalDrivingLicenseApplicationsID,int LicenseClass)
        {
            bool isExist = false;
            string query = "    SELECT found=1 FROM LocalDrivingLicenseApplications L INNER JOIN Applications A     ON L.ApplicationID = A.ApplicationID WHERE L.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID  AND L.LicenseClassID = @LicenseClass AND A.ApplicationStatus != 2;      ";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationsID); // replace with actual value
            command.Parameters.AddWithValue("@LicenseClass", LicenseClass); // replace with actual value
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                isExist = result != null;

            }
            catch (Exception ex)
            {
                isExist = false;
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return isExist;


        }
       
        }

    }

