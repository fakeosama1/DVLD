using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public static class clsPeopleDataAccess
    {

        public static DataTable GetAllPeople(string selectedField="",string Search = "")
        {
            DataTable dt = new DataTable();
            HashSet<string> allowedFields = new HashSet<string> {
    "PersonID", "NationalNo", "FirstName", "SecondName", "ThirdName",
    "LastName", "Gendor", "DateOfBirth", "CountryName", "Address",
    "Phone", "Email", "ImagePath"
};
            string Query = "";
            if (!allowedFields.Contains(selectedField))
                Query = "SELECT People.PersonID, People.NationalNo, People.FirstName, People.SecondName, People.ThirdName, People.LastName, People.Gendor, People.DateOfBirth, Countries.CountryName, People.Address, People.Phone, People.Email, People.ImagePath \" +\r\n               \"FROM Countries INNER JOIN People ON Countries.CountryID = People.NationalityCountryID";

            else
            {
                Query = $"SELECT People.PersonID, People.NationalNo, People.FirstName, People.SecondName, People.ThirdName, People.LastName, People.Gendor, People.DateOfBirth, Countries.CountryName, People.Address, People.Phone, People.Email, People.ImagePath " +
               "FROM Countries INNER JOIN People ON Countries.CountryID = People.NationalityCountryID " +
               $"WHERE [{selectedField}] LIKE @Search";
            }
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(Query, connection);
            if (allowedFields.Contains(selectedField))
                command.Parameters.AddWithValue("@Search", "%" + Search + "%");

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if ((reader.HasRows))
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
                //command
            }
            finally
            {
                connection.Close();
            }
            return dt;


        }
        public static bool Find(int PersonID, ref string NationalNo, ref string FirstName, ref string SecondName, ref string ThirdName,
           ref string LastName, ref byte Gender, ref DateTime DateofBirth, ref int CountryID, ref string Address, ref string Phone, ref string Email, ref string ImagePath)
        {
            bool IsFound = false;
            string query = "select * from People where PersonID=@PersonID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    NationalNo = (string)reader["NationalNo"];
                    FirstName = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];
                    ThirdName = reader["ThirdName"] != DBNull.Value ? (string)reader["ThirdName"] : null;
                    LastName = (string)reader["LastName"];
                    Gender = (byte)reader["Gendor"];
                    DateofBirth = (DateTime)reader["DateOfBirth"];
                    CountryID = (int)reader["NationalityCountryID"];
                    Address = reader["Address"] != DBNull.Value ? (string)reader["Address"] : null;
                    Phone = (string)reader["Phone"];
                    Email = reader["Email"] != DBNull.Value ? (string)reader["Email"] : null;
                    ImagePath = reader["ImagePath"] != DBNull.Value ? (string)reader["ImagePath"] : null;

                }
                else
                {
                    IsFound = false;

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
        public static bool isExist(string NationalID)
        {
            bool IsExist = false;
            string query = "select found=1 from People where NationalNo=@NationalNo";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationalID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                IsExist = reader.HasRows;
                reader.Close();


            }
            catch
            {
                IsExist = false;
            }
            finally
            {
                connection.Close();
            }
            return IsExist;
        }

        public static bool Find(string NationalNo, ref int PersonID, ref string FirstName, ref string SecondName, ref string ThirdName,
          ref string LastName, ref byte Gender, ref DateTime DateofBirth, ref int CountryID, ref string Address, ref string Phone, ref string Email, ref string ImagePath)
        {
            bool IsFound = false;
            string query = "select * from People where NationalNo=@NationalNo";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    PersonID = (int)reader["PersonID"];
                    FirstName = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];
                    ThirdName = reader["ThirdName"] != DBNull.Value ? (string)reader["ThirdName"] : null;
                    LastName = (string)reader["LastName"];
                    Gender = (byte)reader["Gendor"];
                    DateofBirth = (DateTime)reader["DateOfBirth"];
                    CountryID = (int)reader["NationalityCountryID"];
                    Address = reader["Address"] != DBNull.Value ? (string)reader["Address"] : null;
                    Phone = (string)reader["Phone"];
                    Email = reader["Email"] != DBNull.Value ? (string)reader["Email"] : null;
                    ImagePath = reader["ImagePath"] != DBNull.Value ? (string)reader["ImagePath"] : null;

                }
                else
                {
                    IsFound = false;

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
        public static bool IsExist(int PersonID)
        {
            bool isExist = false;
            string query = "select found=1 from People Where  PersonID=@PersonID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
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
        public static bool DeletePerson(int PersonID)
        {
            int RowsAffected = 0;
            string query = "DELETE FROM People WHERE PersonID=@PersonID";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                connection.Open();
                RowsAffected = command.ExecuteNonQuery();
            }
            catch
            {
                RowsAffected = 0;
            }
            finally
            {
                connection.Close();
            }
            return (RowsAffected > 0);
        }
        public static int AddNewPerson(string NationalNo, string FirstName, string SecondName, string ThirdName,
          string LastName, byte Gender, DateTime DateofBirth, int CountryID, string Address, string Phone, string Email, string ImagePath)
        {
            int PersonID = -1;
            string query = @"INSERT INTO [dbo].[People]
           ([NationalNo]
           ,[FirstName]
           ,[SecondName]
           ,[ThirdName]
           ,[LastName]
           ,[DateOfBirth]
           ,[Gendor]
           ,[Address]
           ,[Phone]
           ,[Email]
           ,[NationalityCountryID]
           ,[ImagePath])
     VALUES
           (@NationalNo
           ,@FirstName
           ,@SecondName
           ,@ThirdName
           ,@LastName
           ,@DateOfBirth
           ,@Gender
           ,@Address
           ,@Phone
           ,@Email
           ,@NationalityCountryID
           ,@ImagePath);

     SELECT SCOPE_IDENTITY();";
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@DateOfBirth", DateofBirth);
            command.Parameters.AddWithValue("@Gender", Gender);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@NationalityCountryID", CountryID);
            if (!string.IsNullOrEmpty(ImagePath))
                command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                command.Parameters.AddWithValue("@ImagePath", DBNull.Value);

            if (!string.IsNullOrEmpty(ThirdName))
                command.Parameters.AddWithValue("@ThirdName", ThirdName);
            else
                command.Parameters.AddWithValue("@ThirdName", DBNull.Value);

            if (!string.IsNullOrEmpty(Email))
                command.Parameters.AddWithValue("@Email", Email);
            else
                command.Parameters.AddWithValue("@Email", DBNull.Value);

            try
            {
                connection.Open();
                object reader = command.ExecuteScalar();
                if (reader != null && int.TryParse(reader.ToString(), out int insertedID))
                {
                    PersonID = insertedID;
                }

            }
            catch
            {

            }
            finally
            {
                connection.Close();
            }
            return PersonID;

        }
        public static bool UpdatePerson(int PersonID,string NationalNo, string FirstName, string SecondName, string ThirdName,
          string LastName, byte Gender, DateTime DateofBirth, int CountryID, string Address, string Phone, string Email, string ImagePath)
        {


            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"UPDATE People
   SET NationalNo = @NationalNo,
       FirstName = @FirstName,
       SecondName = @SecondName,
       ThirdName = @ThirdName,
       LastName = @LastName,
       Gendor = @Gender,
       DateOfBirth = @DateOfBirth,
       NationalityCountryID = @NationalityCountryID,
       Address = @Address,
       Phone = @Phone,
       Email = @Email,
       ImagePath = @ImagePath
 WHERE PersonID = @PersonID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@DateOfBirth", DateofBirth);
            command.Parameters.AddWithValue("@Gender", Gender);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@NationalityCountryID", CountryID);
            if (!string.IsNullOrEmpty(ImagePath))
                command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                command.Parameters.AddWithValue("@ImagePath", DBNull.Value);

            if (!string.IsNullOrEmpty(ThirdName))
                command.Parameters.AddWithValue("@ThirdName", ThirdName);
            else
                command.Parameters.AddWithValue("@ThirdName", DBNull.Value);

            if (!string.IsNullOrEmpty(Email))
                command.Parameters.AddWithValue("@Email", Email);
            else
                command.Parameters.AddWithValue("@Email", DBNull.Value);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            int rowsAffected = 0;
            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch
            {
                rowsAffected = -1;
            }
            finally
            {
                connection.Close();
            }
            return (rowsAffected > 0);



        }
    }
}
   

