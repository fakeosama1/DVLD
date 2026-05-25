using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccessLayer;
using static System.Net.Mime.MediaTypeNames;
using static DVLD_BusinessLayer.clsLicense;
namespace DVLD_BusinessLayer
{
   public class clsLicense
    {
        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public int LicenseClass { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public decimal PaidFees { get; set; }
        public string Notes { get; set; }
        public bool IsActive { get; set; }
    
        public enum enIssueReason { FirstTime = 1, Renew = 2, DamagedReplacement = 3, LostReplacement = 4 };
        public enIssueReason IssueReason { set; get; }
        public clsLicenseClasses LicenseClassIfo
        {
            get
            {
                return clsLicenseClasses.Find(this.LicenseClass);
            }
        }
        public clsDriver DriverInfo
        {
            get
            {
                return clsDriver.Find(this.DriverID);
            }
        }
        public short CreatedByUserID { get; set; }
        public clsLicense() {
            LicenseID = -1;
            ApplicationID = -1;
            DriverID = -1;
            LicenseClass = -1;
            IssueDate = DateTime.Now;
            ExpirationDate = DateTime.Now;
            PaidFees = 0;
            Notes = string.Empty;
            IsActive = true;
        
            CreatedByUserID = -1;
            DriverID = -1;
            LicenseClass = -1;
            IssueDate = DateTime.Now;
            ExpirationDate = DateTime.Now;
            PaidFees = 0;
            Notes = string.Empty;
            IsActive = true;
            IssueReason = enIssueReason.FirstTime;
            


        }
        private clsLicense(int licenseID, int applicationID, int driverID, int licenseClass, DateTime issueDate, DateTime expirationDate, decimal paidFees, string notes, bool isActive, enIssueReason issueReason, short createdByUserID)
        {
            LicenseID = licenseID;
            ApplicationID = applicationID;
            DriverID = driverID;
            LicenseClass = licenseClass;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            PaidFees = paidFees;
            Notes = notes;
            IsActive = isActive;
            IssueReason = issueReason;
            CreatedByUserID = createdByUserID;
        }
        public static DataTable GetAllLicense(int PersonID)
        {
           return clsLicenseDataAccess.GetTheDriverLicenses(PersonID);
        }
        public static clsLicense FindByApplicationID(int ApplicationID)
        {

            int LicenseID = -1;
            int driverID = -1;
            int licenseClass = -1;
            DateTime issueDate = DateTime.Now;
            DateTime expirationDate = DateTime.Now;
            decimal paidFees = 0;
            string notes = string.Empty;
            bool isActive = true;
            byte issueReason = 1;
            short createdByUserID = -1;
            if (clsLicenseDataAccess.FindByApplicationID(ApplicationID, ref LicenseID, ref driverID, ref licenseClass, ref issueDate, ref expirationDate, ref paidFees, ref notes, ref isActive, ref issueReason, ref createdByUserID))
            {
                return new clsLicense(LicenseID, ApplicationID, driverID, licenseClass, issueDate, expirationDate, paidFees, notes, isActive,(enIssueReason) issueReason, createdByUserID);
            }
            else
            {
                return null;

            }
        }
        public static clsLicense Find(int LicenseID)
        {
            int applicationID = -1;
            int driverID = -1;
            int licenseClass = -1;
            DateTime issueDate = DateTime.Now;
            DateTime expirationDate = DateTime.Now;
            decimal paidFees = 0;
            string notes = string.Empty;
            bool isActive = true;
            byte issueReason = 1;
            short createdByUserID = -1;
            if (clsLicenseDataAccess.Find(LicenseID, ref applicationID, ref driverID, ref licenseClass, ref issueDate, ref expirationDate, ref paidFees, ref notes, ref isActive, ref issueReason, ref createdByUserID))
            {
                return new clsLicense(LicenseID, applicationID, driverID, licenseClass, issueDate, expirationDate, paidFees, notes, isActive, (enIssueReason)issueReason, createdByUserID);
            }
            else
            {
                return null;
            }





        }
        public static bool DeactivateLicense(int LicenseID)
        {
            return clsLicenseDataAccess.DeactivateLicense(LicenseID);
        }
        public  bool DeactivateLicense()
        {
            return clsLicenseDataAccess.DeactivateLicense(this.LicenseID);
        }
        public static bool IsLicenseNotClass3(int LicenseID)
        {
            return clsLicenseDataAccess.IsLicenseNotClass3(LicenseID);
        }
        public static bool GetLicenseIDByApplcation(int ApplcationID, ref int LicenseID)
        {
            return clsLicenseDataAccess.GetLicenseIDByApplcation(ApplcationID, ref LicenseID);
        }
        public static bool IsLicenseActive(int LicenseID)
        {
            return clsLicenseDataAccess.IsLicenseActive(LicenseID);
        }
        public  bool IsLicenseActive()
        {
            return clsLicenseDataAccess.IsLicenseActive(this.LicenseID);
        }
        public static bool IsLicenseExpired(int LicenseID)
        {
            return clsLicenseDataAccess.IsLicenseExpired(LicenseID);
        }
        public  bool IsLicenseExpired()
        {
            return (this.ExpirationDate < DateTime.Now);
        }
        public static bool isLicenseDetained(int LicenseID)
        {
            return clsLicenseDataAccess.isLicenseDetained(LicenseID);
        }
        public static bool IsLicenseExist(int ApplicationID)
        {
            return clsLicenseDataAccess.isLicenseExist(ApplicationID);
        }
        private bool _AddNewLicense()
        {
            this.LicenseID = clsLicenseDataAccess.AddNewLicense(this.ApplicationID, this.DriverID, this.LicenseClass, this.IssueDate, this.ExpirationDate, this.PaidFees, this.Notes, this.IsActive,(byte) this.IssueReason, this.CreatedByUserID);
            return (this.LicenseID > 0);
        }
        public clsLicense RenewLicense(string Notes, short CreatedByUserID)
        {

            //First Create Applicaiton 
            clsRenewLicenseApplication Application = new clsRenewLicenseApplication();

            Application.applicationPersonID = this.DriverInfo.PersonID;
    
     

            if (!Application.Save())
            {
                return null;
            }

            clsLicense NewLicense = new clsLicense();

            NewLicense.ApplicationID = Application.ApplicationID;
            NewLicense.DriverID = this.DriverID;
            NewLicense.LicenseClass = this.LicenseClass;
            NewLicense.IssueDate = DateTime.Now;

            int DefaultValidityLength = this.LicenseClassIfo.DefaultValidityLength;

            NewLicense.ExpirationDate = DateTime.Now.AddYears(DefaultValidityLength);
            NewLicense.Notes = Notes;
            NewLicense.PaidFees = this.LicenseClassIfo.LicenseClassFees;
            NewLicense.IsActive = true;
            NewLicense.IssueReason = clsLicense.enIssueReason.Renew;
            NewLicense.CreatedByUserID = CreatedByUserID;


            if (!NewLicense.Save())
            {
                return null;
            }

            //we need to deactivate the old License.
            DeactivateLicense();

            return NewLicense;
        }
        private int SaveApplcation(enIssueReason IssueReason)
        {
            int ApplcationID = -1;
            if (IssueReason == enIssueReason.DamagedReplacement)
            {
                clsReplacmentForDamagedApplcation replace = new clsReplacmentForDamagedApplcation();
                replace.applicationPersonID = this.DriverInfo.PersonID;
                if (replace.Save())
                {
                    ApplcationID = replace.ApplicationID;
                }
            }
            else
            {
                clsReplacmentforLostLicenseApplcation replace = new clsReplacmentforLostLicenseApplcation();
                replace.applicationPersonID = this.DriverInfo.PersonID;
                if (replace.Save())
                {
                    ApplcationID = replace.ApplicationID;
                }
            }
            return ApplcationID;
        }
        public clsLicense Replace(enIssueReason IssueReason, short CreatedByUserID)
        {


        
       
            int applcationID = SaveApplcation(IssueReason);




            clsLicense NewLicense = new clsLicense();

            NewLicense.ApplicationID = applcationID;
            NewLicense.DriverID = this.DriverID;
            NewLicense.LicenseClass = this.LicenseClass;
            NewLicense.IssueDate = DateTime.Now;
            NewLicense.ExpirationDate = this.ExpirationDate;
            NewLicense.Notes = this.Notes;
            NewLicense.PaidFees = 0;// no fees for the license because it's a replacement.
            NewLicense.IsActive = true;
            NewLicense.IssueReason = IssueReason;
            NewLicense.CreatedByUserID = CreatedByUserID;



            if (!NewLicense.Save())
            {
                return null;
            }

            //we need to deactivate the old License.
            DeactivateLicense();

            return NewLicense;
        }

        public bool Save()
        {
            return _AddNewLicense();
        }



    }
}
