using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccessLayer;
namespace DVLD_BusinessLayer
{
    public class clsLicenseClasses
    {
        public int LicenseClassID
        {
            get; set;
        }
        public string ClassName
        {
            get; set;
        }
        public int MinimumAllowedAge
        {
            get; set;
        }
        public decimal LicenseClassFees
        {
            get; set;
        }
        public string ClassDescription
        {
            get; set;
        }
        public int DefaultValidityLength
        {
            get; set;
        }
        public clsLicenseClasses()
        {
            LicenseClassID = 0;
            ClassName = "";
            MinimumAllowedAge = 0;
            LicenseClassFees = 0;
            ClassDescription = "";
            DefaultValidityLength = 0;
        }

        private clsLicenseClasses(int LicenseClassID,string ClassName,int MinimumAllowedAge,string ClassDescription, int DefaultValidityLength,decimal LicenseClassFees)
        {
            this.LicenseClassID = LicenseClassID;
            this.ClassName = ClassName;
            this.MinimumAllowedAge = MinimumAllowedAge;
            this.ClassDescription = ClassDescription;
            this.DefaultValidityLength = DefaultValidityLength;
            this.LicenseClassFees = LicenseClassFees;

        }
        public static DataTable GetAllLicenseClasses()
        {
            return clsLicenseClassesDataAccess.GetAllLicenseClassees();
        }
        public static clsLicenseClasses Find(int LicenseClassID)
        {
            string ClassName = "";
            int MinimumAllowedAge = 0;
            string ClassDescription = "";
            int DefaultValidityLength = 0;
            decimal LicenseClassFees = 0;
         if(clsLicenseClassesDataAccess.Find(LicenseClassID, ref ClassName, ref MinimumAllowedAge, ref ClassDescription, ref DefaultValidityLength, ref LicenseClassFees))
            {
                return new clsLicenseClasses(LicenseClassID, ClassName, MinimumAllowedAge, ClassDescription, DefaultValidityLength, LicenseClassFees);
            }
            else
            {
                return null;
            }

        }
        public static bool IsAgeValid(int LicenseClassID, int Age)
        {
            return clsLicenseClassesDataAccess.IsAgeValid(LicenseClassID, Age);
        }

    }
}
