using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccessLayer;
namespace DVLD_BusinessLayer
{
  public  class clsLogin
    {
        public int PersonID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public int UserID { get; set; }
        public byte IsActive { get; set; } // 0 for inactive, 1 for active
        private clsLogin(int personID, string username, string password, int userID, byte isActive)
        {
            PersonID = personID;
            Username = username;
            Password = password;
            UserID = userID;
            IsActive = isActive;
        }
        public clsLogin()
        {
            PersonID = -1;
            Username = string.Empty;
            Password = string.Empty;
            UserID = -1;
            IsActive = 0; // Default to inactive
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
        public static clsLogin ValidLogin(string UserName,string Password)
        {
            int personID = 0;
            int userID = 0;
            byte isActive = 0;
      
            if (clsLoginDataAccess.ValidateLogin(UserName, ComputeHash(Password), ref personID, ref userID, ref isActive))
            {
                return new clsLogin(personID, UserName, Password, userID, isActive);
            }
            else
            {
                return null; // Invalid login
            }

        }
    }
}
