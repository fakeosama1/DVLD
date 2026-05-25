using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccessLayer;
namespace DVLD_BusinessLayer
{
    public class clsApplication
    {
        public enum enMode
        {
            Add = 1, Update = 2
        }
        public enMode Mode;
        public int ApplicationID { get; set; }
        public int applicationPersonID { get; set; }
        public int ApplicationTypeID { get; set; }
        public DateTime ApplicationDate { get; set; }
        public clsPerson ApplicantPerson
        {
            get
            {
                return clsPerson.Find(applicationPersonID);
            }
        }

        public enum enApplicationStatus
        {
            New = 1,
            Cancelled = 2,
            Completed = 3
        }
        public enApplicationStatus ApplicationStatus { get; set; }
        public DateTime LastStatusDate { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public clsApplication()
        {
            ApplicationID = 0;
            applicationPersonID = 0;
            ApplicationTypeID = 0;
            ApplicationDate = DateTime.MinValue;

            LastStatusDate = DateTime.MinValue;
            PaidFees = 0;
            CreatedByUserID = 0;
            Mode = enMode.Add;
        }
        private clsApplication(int applicationID, int applicationPersonID, int applicationTypeID, DateTime applicationDate, DateTime lastStatusDate, decimal paidFees, int createdByUserID, enApplicationStatus enApplicationStatus)
        {
            ApplicationID = applicationID;
            this.applicationPersonID = applicationPersonID;
            ApplicationTypeID = applicationTypeID;
            ApplicationDate = applicationDate;
            LastStatusDate = lastStatusDate;
            PaidFees = paidFees;
            CreatedByUserID = createdByUserID;
            Mode = enMode.Update;
            this.ApplicationStatus = enApplicationStatus;
        }
        public static clsApplication Find(int ApplicationID)
        {
            int applicationPersonID = 0;
            int applicationTypeID = 0;
            DateTime applicationDate = DateTime.MinValue;
            short applicationStatus = 0;
            DateTime lastStatusDate = DateTime.MinValue;
            decimal paidFees = 0;
            int createdByUserID = 0;



            if (clsApplicationsDataAccess.Find(ApplicationID, ref applicationPersonID, ref applicationDate, ref applicationTypeID, ref applicationStatus, ref lastStatusDate, ref paidFees, ref createdByUserID))
            {
                return new clsApplication(ApplicationID, applicationPersonID, applicationTypeID, applicationDate, lastStatusDate, paidFees, createdByUserID, (enApplicationStatus)applicationStatus);
            }
            else
            {
                return null;
            }
        }
        public static bool DeleteApplication(int ApplicationID)
        {
            return clsApplicationsDataAccess.DeleteApplication(ApplicationID);
        }
        private bool _AddnewApplication()
        {
            this.ApplicationID = clsApplicationsDataAccess.AddNewApplication(this.applicationPersonID, this.ApplicationDate, this.ApplicationTypeID, (short)this.ApplicationStatus,  this.PaidFees, this.CreatedByUserID);
            return (this.ApplicationID > 0);

        }
        private bool _UpdateApplication()
        {
            return clsApplicationsDataAccess.UpdateApplications(this.ApplicationID, this.applicationPersonID, this.ApplicationDate, this.ApplicationTypeID, (short)this.ApplicationStatus, this.PaidFees, this.CreatedByUserID);
        }
        public  bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    if (_AddnewApplication())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateApplication();
                default:
                    return false;



            }
        }


        public static bool CancelApplication(int ApplicationID)
        {
            return clsApplicationsDataAccess.CancelApplication(ApplicationID);
        }
        public  bool CancelApplication()
        {
            return clsApplicationsDataAccess.CancelApplication(this.ApplicationID);
        }
        public  bool CompleteLicense()
        {
            return clsApplicationsDataAccess.CompleteLicense(this.ApplicationID);
        }
        public static  bool CompleteLicense(int ApplicationID)
        {
            return clsApplicationsDataAccess.CompleteLicense(ApplicationID);
        }

    }

}
