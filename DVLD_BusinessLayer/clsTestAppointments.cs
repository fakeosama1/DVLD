using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccessLayer;
namespace DVLD_BusinessLayer
{
    public class clsTestAppointments
    {
        private enum enMode
        {
            Add = 1, Update = 2
        }
        enMode _Mode;
        public enum enTestType
        {
            VisionTest=1,
                TheoryTest = 2,
            RoadTest = 3
        }
        public enTestType TestType { get; set; }

        public int AppointmentID { get; set; }
        public int LocalDrivingLicenseApplicationID { get; set; }
        public DateTime AppointmentDate { get; set; }
  
        public decimal PaidFees { get; set; }
        public bool IsLocked { get; set; }
        public int CreatedByUserID { get; set; }
        public int ReatkeTestApplicationID { get; set; } 
        public clsTestAppointments()
        {
            _Mode = enMode.Add;
            AppointmentID = 0;
            LocalDrivingLicenseApplicationID = 0;
            AppointmentDate = DateTime.Now;
            PaidFees = 0;
            IsLocked = false;
            CreatedByUserID = 0;
            ReatkeTestApplicationID = 0;
            
        }
     
        private clsTestAppointments(int AppointmentID,int LocalDrivingLicenseApplicationID,DateTime AppointmentDate,
            decimal PaidFees,bool IsLocked, int CreatedByUserID,int ReatkeTestApplicationID,enTestType TestType)
        {
            this.AppointmentID = AppointmentID;
            this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            this.AppointmentDate = AppointmentDate;
            this.PaidFees = PaidFees;
            this.IsLocked = IsLocked;
            this.CreatedByUserID = CreatedByUserID;
            this.ReatkeTestApplicationID = ReatkeTestApplicationID;
            _Mode = enMode.Update;
            this.TestType = TestType;



        }
        public static byte GetTestTrials(int LDLAID,byte TestType)
        {
            return clsTestAppointmentsDataAccess.GetTestTrials(LDLAID, TestType);


        }
        public static clsTestAppointments Find(int AppointmentID)
        {
            int LocalDrivingLicenseApplicationID = 0;
            DateTime AppointmentDate = DateTime.MinValue;
            decimal PaidFees = 0;
            bool IsLocked = false;
            int CreatedByUserID = 0;
            int ReatkeTestApplicationID = 0;
            short TestType = 0;
            if (clsTestAppointmentsDataAccess.Find(AppointmentID, ref TestType, ref LocalDrivingLicenseApplicationID, ref AppointmentDate, ref PaidFees, ref CreatedByUserID, ref IsLocked, ref ReatkeTestApplicationID))
            {
                return new clsTestAppointments(AppointmentID, LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees, IsLocked, CreatedByUserID, ReatkeTestApplicationID, (enTestType)TestType);
            }
            else
            {
                return null;
            }


        }
        private bool AddNewTestAppointments()
        {
            this.AppointmentID = clsTestAppointmentsDataAccess.AddNewTestAppointments((short)this.TestType, this.LocalDrivingLicenseApplicationID,
                this.AppointmentDate, this.PaidFees, this.CreatedByUserID, this.IsLocked, this.ReatkeTestApplicationID);
            return (this.AppointmentID > 0);
        }
        private bool UpdateTestAppointments()
        {
            return clsTestAppointmentsDataAccess.UpdateTestAppointments(this.AppointmentID, this.AppointmentDate);
        }
        public static bool isTestAppointmentNotLocked(int LocalDrivingLicenseApplicationID, byte TestTypeID)
        {
            return clsTestAppointmentsDataAccess.isTestAppointmentNotLocked(LocalDrivingLicenseApplicationID, TestTypeID);
        }
        public static bool LockTestAppointment(int TestAppointmentID)
        {
            return clsTestAppointmentsDataAccess.LockTestAppointment(TestAppointmentID);
        }
        public static bool IsTestAppointmentLocked(int TestAppointmentID)
        {
            return clsTestAppointmentsDataAccess.IsTestAppointmentLocked(TestAppointmentID);
        }
        public static DataTable GetAllTestAppointment(int LDlaID, int TestTypeID)
        {
            return clsTestAppointmentsDataAccess.GetUserTestAppointments(LDlaID, TestTypeID);

        }
        public static bool IsTestAppointmentExistByLDLA(int LDLA)
        {
            return clsTestAppointmentsDataAccess.IsTestAppointmentExistByLDLA(LDLA);
        }
        public static bool DeleteTestAppointment(int LDLID)
        {
            return clsTestAppointmentsDataAccess.DeleteTestsAppointmentByLocalDrivingLicenseApplicationID(LDLID);
        }

        public bool Save()
        {
            switch(_Mode)
            {
                case enMode.Add:
                    if (AddNewTestAppointments()) {
                        _Mode = enMode.Update;
                        return true;
                                                           
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return UpdateTestAppointments();
                default:
                    return false;
            }
        }


    }
}
