using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public static class clsLoginDataAccess
    {
        public static bool ValidateLogin(string username, string password, ref int personID, ref int userID, ref byte isActive)
        {
            bool isValid = false;
            string query = "SELECT PersonID, UserID,IsActive FROM Users WHERE Username=@Username AND Password=@Password";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Username", username);
            command.Parameters.AddWithValue("@Password", password);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isValid = true;
                    personID = Convert.ToInt32(reader["PersonID"]);
                    userID = Convert.ToInt32(reader["UserID"]);
                    isActive = Convert.ToByte(reader["IsActive"]);
                  
                }
                reader.Close();

            }
            catch
            {
                isValid = false;
            }
            finally
            {
                connection.Close();
            }
            return isValid;

        }
    }
}
