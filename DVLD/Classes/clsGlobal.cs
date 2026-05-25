using DVLD_BusinessLayer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Security.Cryptography;
namespace DVLD.Classes
{
    internal static class clsGlobal
    {
        public static clsUser CurrentUser;
  
        public static bool RememberUsernameAndPassword(string Username, string Password)
        {
         
            try
            {
                string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\YourSoftware";
                string dataToSave = Username + "#//#" + Password;
                string valueName = "DVLDUsernamePassword";
                Registry.SetValue(keyPath, valueName, dataToSave, RegistryValueKind.String);


                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }

        }

        public static bool GetStoredCredential(ref string Username, ref string Password)
        {
            //this will get the stored username and password and will return true if found and false if not found.
            try
            {
                string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\YourSoftware";
                string valueName = "DVLDUsernamePassword";
                string value = Registry.GetValue(keyPath, valueName, null) as string;
                if(value == null)
                {
                    return false;
                }
                string[] result = value.Split(new string[] { "#//#" }, StringSplitOptions.None);
                if (result.Length >= 2)
                {
                    Username = result[0];
                    Password = result[1];
                    return true;
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }
        //    
        }
    }
}
