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
    public static class clsTestAppointmentsDataAccess
    {
        //        select TestAppointmentID, AppointmentDate, PaidFees, IsLocked from TestAppointments
        //where LocalDrivingLicenseApplicationID = 36 and TestTypeID = 1
        public static DataTable GetUserTestAppointments(int LDlaID, int TestTypeID)
        {
            DataTable dt = new DataTable();
            string query = "select TestAppointmentID, AppointmentDate, PaidFees, IsLocked from TestAppointments\r\nwhere LocalDrivingLicenseApplicationID = @LDlaID and TestTypeID = @TestTypeID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LDlaID", LDlaID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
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
        public static bool DoesAttendTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)

        {


            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @" SELECT top 1 Found=1
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN
                                 Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID) 
                            AND(TestAppointments.TestTypeID = @TestTypeID)
                            ORDER BY TestAppointments.TestAppointmentID desc";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    IsFound = true;
                }
            }

            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);

            }

            finally
            {
                connection.Close();
            }

            return IsFound;

        }
        public static bool IsTestAppointmentExistByLDLA(int LDLA)
        {
            bool IsFound = false;
            string query = "    select top 1 found=1 from TestAppointments  where LocalDrivingLicenseApplicationID =@LocalDrivingLicenseApplicationID";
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
        public static bool DeleteTestsAppointmentByLocalDrivingLicenseApplicationID(int LDLA)
        {
            int RowsAffected = 0;
            string query = "delete  from TestAppointments where LocalDrivingLicenseApplicationID =@LocalDrivingLicenseApplicationID";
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
        public static byte GetTestTrials(int LDLAID,byte TestType)
        {
            byte Trial = 0;
            string query = " select COUNT(*) as trial from TestAppointments where TestTypeID = @TestTypeID and LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID and IsLocked=1\r\n";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LDLAID);
            command.Parameters.AddWithValue("@TestTypeID", TestType);
            try { 
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    Trial = Convert.ToByte(reader["trial"]);
                }
                reader.Close();





            }
            catch (Exception ex)
            {
                Trial = 0;
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return Trial;
        }
        /*    public static bool Find(int TestAppointmentID, short TestType, ref int LDlaID, ref string FullName, ref string ClassName, ref DateTime AppointmentDate, ref short Trial, ref decimal PaidFees)
               {
                   bool isFound = false;
                   string query = "SELECT        TestAppointments.LocalDrivingLicenseApplicationID, dbo.People.FirstName + ' ' + dbo.People.SecondName + ' ' + ISNULL(dbo.People.ThirdName, '') \r\n                         + ' ' + dbo.People.LastName AS FullName,LicenseClasses.ClassName, TestAppointments.AppointmentDate,(select count(TestAppointmentID) as RetakeTest from TestAppointments\r\nwhere LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID=TestAppointments.LocalDrivingLicenseApplicationID and TestTypeID=@TestTypeID)  as Trial ,TestAppointments.PaidFees\r\nFROM            LocalDrivingLicenseApplications INNER JOIN\r\n                         TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN\r\n                         Applications ON LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID  INNER JOIN\r\n                         LicenseClasses ON LocalDrivingLicenseApplications.LicenseClassID = LicenseClasses.LicenseClassID INNER JOIN\r\n                         People ON Applications.ApplicantPersonID = People.PersonID\r\n\t\t\t\t\t\t where TestAppointmentID=@TestAppointmentID";
                   SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
                   SqlCommand command = new SqlCommand(query, connection);
                   command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
                   command.Parameters.AddWithValue("@TestTypeID", TestType);
                   try
                   {
                       connection.Open();
                       SqlDataReader reader = command.ExecuteReader();
                       if (reader.Read())
                       {
                           isFound = true;
                           LDlaID = Convert.ToInt32(reader["LocalDrivingLicenseApplicationID"]);
                           FullName = reader["FullName"].ToString();
                           ClassName = reader["ClassName"].ToString();
                           AppointmentDate = Convert.ToDateTime(reader["AppointmentDate"]);
                           Trial = Convert.ToInt16(reader["Trial"]);
                           PaidFees = Convert.ToDecimal(reader["PaidFees"]);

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


               }*/
        public static bool Find(int TestAppointmentID, ref short TestType, ref int LDlaID, ref DateTime AppointmentDate, ref decimal PaidFees, ref int CreatedByUserID, ref bool IsLocked, ref int RetakeTestApplicationID)
        {
            bool isFound = false;
            string query = "select * from  TestAppointments where TestAppointmentID =@TestAppointmentID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    LDlaID = Convert.ToInt32(reader["LocalDrivingLicenseApplicationID"]);
                    TestType = Convert.ToInt16(reader["TestTypeID"]);
                    AppointmentDate = Convert.ToDateTime(reader["AppointmentDate"]);
                    PaidFees = Convert.ToDecimal(reader["PaidFees"]);
                    CreatedByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
                    IsLocked = Convert.ToBoolean(reader["IsLocked"]);
                    if (reader["RetakeTestApplicationID"] != DBNull.Value)
                        RetakeTestApplicationID = Convert.ToInt32(reader["RetakeTestApplicationID"]);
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
        public static int AddNewTestAppointments(int TestTypeID, int LocalDrivingLicenseApplicationID, DateTime AppointmentDate, decimal PaidFees, int CreatedByUserID, bool IsLocked, int RetakeTestApplicationID = -1)
        {
            int NewTestAppointmentID = -1;
            string query = " insert into TestAppointments(TestTypeID,LocalDrivingLicenseApplicationID,AppointmentDate,PaidFees,CreatedByUserID,IsLocked,RetakeTestApplicationID) values(@TestTypeID,@LocalDrivingLicenseApplicationID,@AppointmentDate,@PaidFees,@CreatedByUserID,@IsLocked,@RetakeTestApplicationID); SELECT SCOPE_IDENTITY();";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@IsLocked", IsLocked);
            if (RetakeTestApplicationID == -1)
                command.Parameters.AddWithValue("@RetakeTestApplicationID", DBNull.Value);
            else
                command.Parameters.AddWithValue("@RetakeTestApplicationID", RetakeTestApplicationID);
            try
            {
                connection.Open();
                object reader = command.ExecuteScalar();
                if (reader != null && int.TryParse(reader.ToString(), out int insertedID))
                {
                    NewTestAppointmentID = insertedID;
                }


            }
            catch (Exception ex)
            {
                NewTestAppointmentID = -1;
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return NewTestAppointmentID;
        }
        public static bool UpdateTestAppointments(int TestAppointmentID, DateTime AppointmentDate)
        {
            bool isUpdated = false;
            string query = "update TestAppointments set AppointmentDate=@AppointmentDate where TestAppointmentID=@TestAppointmentID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
            try
            {
                connection.Open();
                command.ExecuteNonQuery();
                isUpdated = true;

            }
            catch (Exception ex)
            {
                isUpdated = false;
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return isUpdated;
        }
        public static bool LockTestAppointment(int TestAppointmentID)
        {
            bool isLocked = false;
            string query = "update TestAppointments set IsLocked=1 where TestAppointmentID=@TestAppointmentID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            try
            {
                connection.Open();
                command.ExecuteNonQuery();
                isLocked = true;
            }
            catch (Exception ex)
            {
                isLocked = false;
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return isLocked;
        }
        public static bool IsTestAppointmentLocked(int TestAppointmentID)
        {
            bool isLocked = false;
            string query = "select top 1 * from TestAppointments where TestAppointmentID=@TestAppointmentID and IsLocked=1";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                isLocked = result != null;
            }
            catch (Exception ex)
            {
                isLocked = false;
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return isLocked;
        }
        public static bool isTestAppointmentNotLocked(int LocalDrivingLicenseApplicationID, byte TestTypeID)
        {
            bool isLocked = false;
            string query = "select top 1 * from TestAppointments where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID and IsLocked=0 and TestTypeID=@TestTypeID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                isLocked = result != null;
            }
            catch (Exception ex)
            {
                isLocked = false;
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return isLocked;
        }


    }
}
