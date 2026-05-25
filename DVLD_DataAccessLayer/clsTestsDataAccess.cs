using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Runtime.Remoting.Messaging;

namespace DVLD_DataAccessLayer
{
    public static class clsTestsDataAccess
    {
        public  static bool TestsPassed(int LDLA,ref byte TestPassed)
        {
            bool IsFound = false;
            string query = "SELECT       COUNT(TestTypeID) as PassedTests\r\nFROM            TestAppointments INNER JOIN\r\n                         Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID\r\n\t\t\t\t\t\t where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID and Tests.TestResult=1";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LDLA);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    TestPassed = Convert.ToByte(reader["PassedTests"]);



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
        public static bool IsTestExistByLDLA(int LDLA)
        {
            bool IsFound = false;
            string query = "select  top 1 found=1         \r\nFROM            TestAppointments INNER JOIN\r\n                         Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID\r\n\t\t\t\t\t\t where LocalDrivingLicenseApplicationID =@LocalDrivingLicenseApplicationID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LDLA);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                IsFound = (result != null);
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
        public static bool DeleteTestsByLocalDrivingLicenseApplicationID(int LDLA)
        {
            int RowsAffected = 0;
            string query = "delete Tests       \r\nFROM            TestAppointments INNER JOIN\r\n                         Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID\r\n\t\t\t\t\t\t where LocalDrivingLicenseApplicationID =@LocalDrivingLicenseApplicationID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LDLA);
            try
            {
                connection.Open();
                RowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                // هنا ممكن تطبع أو تسجل الخطأ
                Console.WriteLine(ex.Message);
                RowsAffected = -1;
            }
            finally
            {
                connection.Close();
            }
            return (RowsAffected > 0);

        }
        public static bool IsTestPassed(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            bool IsPassed = false;
            string query = "SELECT    top 1 * \r\nFROM            TestAppointments INNER JOIN\r\n                         Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID\r\n\t\t\t\t\t\t where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID and TestTypeID=@TestTypeID\r\n\t\t\t\t\t\t  and TestResult=1 order by AppointmentDate desc";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                IsPassed = (result != null);


            }
            catch (Exception ex)
            {
                // هنا ممكن تطبع أو تسجل الخطأ
                Console.WriteLine(ex.Message);
                IsPassed = false;
            }
            finally
            {
                connection.Close();
            }
            return IsPassed;


        }
        public static int AddNewTest(int TestAppointmentID, byte TestResult, int CreatedByUserID,string Notes)
        {
            int newTestID = -1;
            string query = "INSERT INTO [dbo].[Tests]          ([TestAppointmentID]           ,[TestResult]           ,[Notes]           ,[CreatedByUserID])  VALUES           (@TestAppointmentID           ,@TestResult           ,@Notes           ,@CreatedByUserID); SELECT SCOPE_IDENTITY();";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            command.Parameters.AddWithValue("@TestResult", TestResult);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            if(string.IsNullOrEmpty(Notes))
                command.Parameters.AddWithValue("@Notes", DBNull.Value);
            else
                command.Parameters.AddWithValue("@Notes", Notes);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if(result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    newTestID = insertedID;
                }

            }
            catch (Exception ex)
            {
                // هنا ممكن تطبع أو تسجل الخطأ
                Console.WriteLine(ex.Message);
                newTestID = -1;
            }
            finally
            {
                connection.Close();
            }
            return newTestID;


        }

    }
}
