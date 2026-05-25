using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccessLayer;
using static System.Net.Mime.MediaTypeNames;
namespace DVLD_BusinessLayer
{
    public class clsLocalDrivingLicnseApplications:clsApplication
    {


        private enum enMode
        {
            Add = 1, Update = 2
        }
      private  enMode _Mode;

        public int LocalDrivingLicenseApplicationID { get; set; }
    
        public int LicenseClassID { get; set; }

        public clsLicenseClasses LicenseClass
        {
            get
            {
                return clsLicenseClasses.Find(this.LicenseClassID);
            }
        }

        public static DataTable GetAllLocalDrivingLicenseApplication()
        {
            return clsLocalDrivingLicenseApplicationsDataAccess.GetAllLocalDrivingLicense();

        }
        public clsLocalDrivingLicnseApplications()
        {
            LocalDrivingLicenseApplicationID = 0;
            ApplicationID = 0;
            LicenseClassID = 0;
            _Mode = enMode.Add;
        }
        private clsLocalDrivingLicnseApplications(int LocalDrivingLicenseApplicationID, int ApplicationID, int ApplicantPersonID,
            DateTime ApplicationDate, int ApplicationTypeID,
             enApplicationStatus ApplicationStatus, DateTime LastStatusDate,
             decimal PaidFees, int CreatedByUserID, int LicenseClassID)

        {
            this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID; ;
            this.ApplicationID = ApplicationID;
            this.applicationPersonID = ApplicantPersonID;
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = (int)ApplicationTypeID;
            this.ApplicationStatus = ApplicationStatus;
            this.LastStatusDate = LastStatusDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.LicenseClassID = LicenseClassID;
          
            _Mode = enMode.Update;
        }
        public static bool IsClassExist(int ApplicationID, int LicenseClassID)
        {
            return clsLocalDrivingLicenseApplicationsDataAccess.IsLicenseClassExist(ApplicationID, LicenseClassID);
        }
        public static bool IsLicenseClassExistByPerson(int ApplicationIDPerson,int ClassLicenseID)
        {
            return clsLocalDrivingLicenseApplicationsDataAccess.IsLicenseClassExistByPerson(ApplicationIDPerson, ClassLicenseID);


        }
        public bool DoesAttendTestType(byte TestTypeID)
        {
            return clsTestAppointmentsDataAccess.DoesAttendTestType(this.LocalDrivingLicenseApplicationID, TestTypeID);
        }
        public static clsLocalDrivingLicnseApplications Find(int LocalDrivingLicenseApplicationID)
        {
          
            int ApplicationID = 0;
            int LicenseClassID = 0;
            if (clsLocalDrivingLicenseApplicationsDataAccess.Find(LocalDrivingLicenseApplicationID, ref ApplicationID, ref LicenseClassID))
            {
                clsApplication application = clsApplication.Find(ApplicationID);
                if (application == null)
                {
                    return null;
                }
                return new clsLocalDrivingLicnseApplications(
                    LocalDrivingLicenseApplicationID, application.ApplicationID,
                    application.applicationPersonID,
                                     application.ApplicationDate, application.ApplicationTypeID,
                                    (enApplicationStatus)application.ApplicationStatus, application.LastStatusDate,
                                     application.PaidFees, application.CreatedByUserID, LicenseClassID);
            }

            else
            {
                return null;
            }
        }

        public static bool IsLicenseExistByPersonID(int PersonID, int LicenseClassID) {

            return clsLicenseDataAccess.isLicenseExistByPersonID(PersonID, LicenseClassID);
      
        }
        public  bool IsLicenseExistByPersonID()
        {

           return clsLicenseDataAccess.isLicenseExistByPersonID(this.applicationPersonID,this.LicenseClassID);

        }

        public static bool Delete(int LocalDrivingLicenseApplicationID)
        {
            return clsLocalDrivingLicenseApplicationsDataAccess.DeleteLocalDrivingLicense(LocalDrivingLicenseApplicationID);

        }
        private bool _AddNewLocalApplications()
        {
            this.LocalDrivingLicenseApplicationID = clsLocalDrivingLicenseApplicationsDataAccess.AddLocalDrivingLicense(this.ApplicationID, this.LicenseClassID);
            return (this.LocalDrivingLicenseApplicationID > 0);
        }
        private bool _UpdateLocalApplications()
        {
            return clsLocalDrivingLicenseApplicationsDataAccess.UpdateLocalDrivingLicense(this.LocalDrivingLicenseApplicationID, this.ApplicationID, this.LicenseClassID);
        }
        public int IssueLicenseForTheFirtTime(string Notes, int CreatedByUserID)
        {
            int DriverID = -1;

            clsDriver Driver = clsDriver.GetDriverID(this.applicationPersonID);

            if (Driver == null)
            {
                //we check if the driver already there for this person.
                Driver = new clsDriver();

                Driver.PersonID = this.applicationPersonID;
                Driver.CreatedByUserID = CreatedByUserID;
                if (Driver.Save())
                {
                    DriverID = Driver.DriverID;
                }
                else
                {
                    return -1;
                }
            }
            else
            {
                DriverID = Driver.DriverID;
            }
            //now we diver is there, so we add new licesnse

            clsLicense License = new clsLicense();
            License.ApplicationID = this.ApplicationID;
            License.DriverID = DriverID;
            License.LicenseClass = this.LicenseClassID;
            License.IssueDate = DateTime.Now;
            License.ExpirationDate = DateTime.Now.AddYears(this.LicenseClass.DefaultValidityLength);
            License.Notes = Notes;
            License.PaidFees = this.LicenseClass.LicenseClassFees;
            License.IsActive = true;
            License.IssueReason = clsLicense.enIssueReason.FirstTime;
            License.CreatedByUserID = (short)CreatedByUserID;

            if (License.Save())
            {
                //now we should set the application status to complete.
                this.CompleteLicense();

                return License.LicenseID;
            }

            else
                return -1;
        }
        public bool Save()
        {
            base.Mode = (clsApplication.enMode) _Mode;
            if (!base.Save())
                return false;
            switch (_Mode)

            {
                case enMode.Add:
                    if (this._AddNewLocalApplications())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return this._UpdateLocalApplications();
                default:
                    return false;
            }
        }

    }
}
