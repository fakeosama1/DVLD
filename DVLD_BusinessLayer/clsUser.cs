using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using DVLD_BusinessLayer;
using DVLD_DataAccessLayer;
namespace DVLD_BusinessLayer
{
    public class clsUser
    {

        public enum enMode
        {
            Add = 1, Update = 2
        }
        private enMode _Mode;
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Password { get
                ; set;
        }
        public byte IsActive { get; set; }
        public int PersonID { get; set; }
        private string HashPassword
        {
            get
            {
                return ComputeHash(Password);
            }
        }
        private static string ComputeHash(string input)
        {
            //SHA is Secutred Hash Algorithm.
            // Create an instance of the SHA-256 algorithm
            using (SHA256 sha256 = SHA256.Create())
            {
                // Compute the hash value from the UTF-8 encoded input string
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));

                // Convert the byte array to a lowercase hexadecimal string
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }

        public clsUser()
        {
            UserID = 0;
            Username = string.Empty;
            Password = string.Empty;
            IsActive = 0;
            PersonID = 0;
            _Mode = enMode.Add;
        }
        private clsUser(int userID, string username, string password, byte isActive, int personID)
        {
            UserID = userID;
            Username = username;
            Password = password;
            IsActive = isActive;
            PersonID = personID;
            _Mode = enMode.Update;
        }
        public static clsUser Find(int UserID) { 
        string Username = string.Empty;
            string Password = string.Empty;
            byte IsActive = 0;
            int PersonID = 0;
            if(clsUserDataAccess.Find(UserID, ref Password, ref Username, ref PersonID, ref IsActive))
            {
                return new clsUser(UserID, Username, Password, IsActive, PersonID);
            }
            else
            {
                return null;
            }




        }
        public static clsUser FindByPersonID(int PersonID)
        {
            string Username = string.Empty;
            string Password = string.Empty;
            byte IsActive = 0;
            int UserID = 0;
            if (clsUserDataAccess.FindByPersonID(PersonID, ref Password, ref Username, ref UserID, ref IsActive))
            {
                return new clsUser(UserID, Username, Password, IsActive, PersonID);
            }
            else
            {
                return null;
            }
        }
        public static bool DeleteUser(int UserID)
        {
            return clsUserDataAccess.DeleteUser(UserID);
        }
      private bool _UpdateUser()
        {
            return clsUserDataAccess.UpdateUser(this.UserID, this.HashPassword, this.Username, this.PersonID,this.IsActive );
        }
        private bool _AddUser()
        {
            
            this.UserID = clsUserDataAccess.AddNewUser(this.HashPassword, this.Username, this.PersonID, this.IsActive);
            return (this.UserID !=-1);
        }
        public static DataTable GetAllUsers(string SelectedField = "", string Search = "")
        {
            return clsUserDataAccess.GetAllUsers(SelectedField, Search);
        }
        public  static bool IsExist(int UserID)
        {
            return clsUserDataAccess.IsExist(UserID);
        }
        public static bool IsExistByPersonID(int PersonID)
        {
            return clsUserDataAccess.IsExistbyPersonID(PersonID);
        }
        public static bool ChangePassword(int UserID,string Password)
        {
         
            return clsUserDataAccess.UpdatePassword(UserID, ComputeHash(Password));

        }
        public static bool isPasswordCorrect(int UserID,string Password)
        {
            return clsUserDataAccess.IsPasswordCorrect(UserID, ComputeHash(Password));
        }
        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.Add:
                    { 
                    if(_AddUser())
                        {
                            _Mode = enMode.Update; // Change mode to Update after successful addition
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    case enMode.Update:
                    {
                       
                        return _UpdateUser();
                    }
                default:
                    return false;


            }
        
        
        }

    }
}
