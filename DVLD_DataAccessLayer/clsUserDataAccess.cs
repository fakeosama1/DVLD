using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public static class clsUserDataAccess
    {


        public static DataTable GetAllUsers(string SelectedField="",string Search="")
        {
            DataTable dt = new DataTable();
            HashSet<string> allowedFields = new HashSet<string>
            {
                "UserID", "FullName", "PersonID", "UserName", "IsActive"


            };
            string query = "";
            if (allowedFields.Contains(SelectedField))
            {
                if (SelectedField == "IsActive" && Search == "All")
                {
                    query = "SELECT        Users.UserID,\t People.FirstName + ' ' +\r\n  People.SecondName + ' ' +\r\n  ISNULL(People.ThirdName + ' ', '') +\r\n  People.LastName AS FullName,People.PersonID, Users.UserName, Users.IsActive\r\nFROM            People INNER JOIN\r\n                         Users ON People.PersonID = Users.PersonID\r\n";
                }
                else
                {
                    if(SelectedField=="FullName")
                    {
                        SelectedField = "People.FirstName + ' ' + People.SecondName + ' ' + ISNULL(People.ThirdName + ' ', '') + People.LastName";
                    }
                    query = $"SELECT        Users.UserID,\t People.FirstName + ' ' +\r\n  People.SecondName + ' ' +\r\n  ISNULL(People.ThirdName + ' ', '') +\r\n  People.LastName AS FullName,People.PersonID, Users.UserName, Users.IsActive\r\nFROM            People INNER JOIN\r\n                       " +
          $"  Users ON People.PersonID = Users.PersonID\r\n" +
          $"    WHERE {SelectedField} LIKE @Search";
                         
                }


            }
            else
            {
                query = "SELECT        Users.UserID,\t People.FirstName + ' ' +\r\n  People.SecondName + ' ' +\r\n  ISNULL(People.ThirdName + ' ', '') +\r\n  People.LastName AS FullName,People.PersonID, Users.UserName, Users.IsActive\r\nFROM            People INNER JOIN\r\n                         Users ON People.PersonID = Users.PersonID\r\n";
            }
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
    command.Parameters.AddWithValue("@Search", "%" + Search + "%");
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

        public static bool FindByPersonID(int PersonID, ref string Password, ref string Username, ref int UserID, ref byte IsActive)
        {
            bool isFound = false;
            string query = "select * from Users where PersonID=@PersonID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    Password = reader["Password"].ToString();
                    Username = reader["Username"].ToString();
                    UserID = Convert.ToInt32(reader["UserID"]);
                    IsActive = Convert.ToByte(reader["IsActive"]);
                }
                else
                {
                    isFound = false;
                }
                reader.Close();
            }
            catch
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }
           
        
        public static bool Find(int UserID, ref string Password, ref string Username, ref int PersonID, ref byte IsActive)
        {
            bool isFound = false;
            string query = "select * from Users where UserID=@UserID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    Password = reader["Password"].ToString();
                    Username = reader["Username"].ToString();
                    PersonID = Convert.ToInt32(reader["PersonID"]);
                    IsActive = Convert.ToByte(reader["IsActive"]);
                }
                else
                {
                    isFound = false;
                }
                reader.Close();



            }
            catch
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }
            return isFound;

        }
        public static bool IsExist(int UserID)
        {
            bool isExist = false;
            string query = "select found=1 from Users where UserID=@UserID";
            SqlConnection connection
                = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                isExist = reader.HasRows;
                reader.Close();


            }
            catch
            {
                isExist = false;
            }
            finally
            {
                connection.Close();
            }
            return isExist;
        }
        public static bool IsExistbyPersonID(int PersonID)
        {
            bool isExist = false;
            string query = "select found=1 from Users where PersonID=@PersonID";
            SqlConnection connection
                = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                isExist = reader.HasRows;
                reader.Close();
            }
            catch
            {
                isExist = false;
            }
            finally
            {
                connection.Close();
            }
            return isExist;
        }
        public static bool IsPasswordCorrect(int UserID,string Password)
        {
            bool isExist = false;
            string query = "select found=1 from Users where @Password=Password and @UserID=UserID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                isExist = reader.HasRows;

            }
            catch
            {
                isExist = false;            }

            finally
            {
                connection.Close();
            }
            return isExist;

        }
        public static bool UpdatePassword(int UserID,string Password)
        {
            int rowsAffected = 0;
            string query = "\r\nUpdate Users\r\n\r\nset Password=@Password\r\nwhere UserID=@UserID\r\n";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                connection.Open();
                rowsAffected= command.ExecuteNonQuery();
            }
            catch
            {
                rowsAffected = 0;
            }
            finally
            {
                connection.Close();

            }
            return (rowsAffected > 0);

        }
        public static int AddNewUser(string Password, string Username, int PersonID, byte IsActive)
        {
            int newUserID = -1;
            string query = "\r\nINSERT INTO [dbo].[Users]\r\n           ([PersonID]\r\n           ,[UserName]\r\n           ,[Password]\r\n           ,[IsActive])\r\n  " +
                "   VALUES\r\n(@PersonID, @Username, @Password, @IsActive);\r\nSELECT SCOPE_IDENTITY();";

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@Username", Username);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            try
            {
                connection.Open();
                object reader = command.ExecuteScalar();
                if (reader != null && int.TryParse(reader.ToString(), out int insertedID))
                {
                    newUserID = insertedID;
                }

            }
            catch
            {
                newUserID = -1;
            }
            finally
            {
                connection.Close();
            }
            return newUserID;
        }
        
        public static bool UpdateUser(int UserID, string Password, string Username, int PersonID, byte IsActive)
        {
            int rowsAffected = 0;
            string query = "UPDATE Users SET Password=@Password, Username=@Username, PersonID=@PersonID, IsActive=@IsActive WHERE UserID=@UserID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@Username", Username);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch
            {
                rowsAffected = 0;
            }
            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }
        public static bool DeleteUser(int UserID) {
            int rowsAffected = 0;
            string query = "delete from Users where UserID=@UserID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch {
                rowsAffected = 0;
                    }
            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }
     
    }
}
