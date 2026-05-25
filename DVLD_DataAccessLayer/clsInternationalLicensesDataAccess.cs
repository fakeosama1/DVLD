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
    public static class clsInternationalLicensesDataAccess
    {
        public static DataTable GetAllInternationalLicenses()
        {
            DataTable dt = new DataTable();
            string query = "select * from InternationalLicenses";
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
        public static DataTable GetDriverInternationalLicenses(int PersonID)
        {
            DataTable dt = new DataTable();
            string query = "SELECT        InternationalLicenses.InternationalLicenseID, InternationalLicenses.ApplicationID, Licenses.LicenseID, InternationalLicenses.IssueDate, InternationalLicenses.ExpirationDate, InternationalLicenses.IsActive\r\nFROM            InternationalLicenses INNER JOIN\r\n                         Drivers ON InternationalLicenses.DriverID = Drivers.DriverID INNER JOIN\r\n                         Licenses ON InternationalLicenses.IssuedUsingLocalLicenseID = Licenses.LicenseID AND Drivers.DriverID = Licenses.DriverID\r\nWHERE       (Drivers.PersonID = @PersonID)";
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
        public static bool Find(int ILicenseID,ref int ApplicationID, ref int DriverID, ref int IssuedUsingLocalLicenseID, ref DateTime IssueDate, ref DateTime ExpirationDate, ref bool IsActive, ref short CreatedByUserID)
        {
            bool isFound = false;
            string query = "select * from InternationalLicenses where InternationalLicenseID =@InternationalLicenseID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@InternationalLicenseID", ILicenseID); // replace with actual value
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    if (reader.Read())
                    {
                      ApplicationID = Convert.ToInt32(reader["ApplicationID"]);
                        DriverID = Convert.ToInt32(reader["DriverID"]);
                        IssuedUsingLocalLicenseID = Convert.ToInt32(reader["IssuedUsingLocalLicenseID"]);
                        IssueDate = Convert.ToDateTime(reader["IssueDate"]);
                        ExpirationDate = Convert.ToDateTime(reader["ExpirationDate"]);
                        IsActive = Convert.ToBoolean(reader["IsActive"]);
                        CreatedByUserID = Convert.ToInt16(reader["CreatedByUserID"]);


                        isFound = true;
                    }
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
        public static int AddNewInternationalLicense(int ApplicationID, int DriverID, int IssuedUsingLocalLicenseID, DateTime IssueDate, DateTime ExpirationDate, bool IsActive, int CreatedByUserID) {

            string query = @"
    UPDATE InternationalLicenses
    SET IsActive = 0
    WHERE DriverID = @DriverID;

    INSERT INTO [dbo].[InternationalLicenses]
        (
            [ApplicationID],
            [DriverID],
            [IssuedUsingLocalLicenseID],
            [IssueDate],
            [ExpirationDate],
            [IsActive],
            [CreatedByUserID]
        )
    VALUES
        (
            @ApplicationID,
            @DriverID,
            @IssuedUsingLocalLicenseID,
            @IssueDate,
            @ExpirationDate,
            @IsActive,
            @CreatedByUserID
        );

    SELECT SCOPE_IDENTITY();
";
            int newInternationalLicenseID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            try {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    newInternationalLicenseID = insertedID;
                }




            }
            catch (Exception ex)
            {
                // هنا ممكن تطبع أو تسجل الخطأ
                Console.WriteLine(ex.Message);
                newInternationalLicenseID = -1;
            }
            finally
            {
                connection.Close();
            }
            return newInternationalLicenseID;





        }
        public static bool DeactivateInternationalLicense(int InternationalLicenseID)
        {
               int rowsAffected = -1;
            string query = "UPDATE [dbo].[InternationalLicenses]   SET [IsActive] = 0     WHERE InternationalLicenseID=@InternationalLicenseID and IsActive=1";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);
       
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
            return (rowsAffected>0);
        }
      
        public  static bool  IsInternationalLicenseExist(int LocalLicenseID)
        {
            bool isExist = false;
            string query = "select found=1 from InternationalLicenses where IssuedUsingLocalLicenseID =@IssuedUsingLocalLicenseID and IsActive=1";

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", LocalLicenseID); // replace with actual value
            try {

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
    }
}
