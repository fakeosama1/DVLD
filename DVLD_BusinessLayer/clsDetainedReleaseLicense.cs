using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccessLayer;
namespace DVLD_BusinessLayer
{
   public class clsDetainedReleaseLicense
    {
        public enum enMode
        {
            Detained=1 ,Release = 2
        }
        private enMode _Mode;
        public int DetainedID { get; set; }
        public int LicenseID { get; set; }
        public DateTime DetainedDate { get; set; }
        public Decimal PaidFines { get; set; }
        public int DetainedByUserID { get; set; }
        public DateTime? ReleasedDate { get; set; }
        public int? ReleasedByUserID { get; set; }
      public  bool IsReleased { get; set; }
        public int? RelaseApplicationsID { get; set; }

        public clsDetainedReleaseLicense()
        {
            DetainedDate = DateTime.Now;
            DetainedByUserID = clsCurrentUser.UserID;
            IsReleased = false;
            PaidFines = 0;
            RelaseApplicationsID = null;
            ReleasedByUserID = null;
            ReleasedDate = null;
            DetainedID = -1;
            LicenseID = -1;
            _Mode = enMode.Detained;

        }
        private clsDetainedReleaseLicense(int DetainedID, int LicenseID, DateTime DetainedDate, Decimal PaidFines, int DetainedByUserID,
            DateTime? ReleasedDate, int? ReleasedByUserID, bool IsReleased, int? RelaseApplicationsID)
        {
            this.DetainedID = DetainedID;
            this.LicenseID = LicenseID;
            this.DetainedDate = DetainedDate;
            this.PaidFines = PaidFines;
            this.DetainedByUserID = DetainedByUserID;
            this.ReleasedDate = ReleasedDate;
            this.ReleasedByUserID = ReleasedByUserID;
            this.IsReleased = IsReleased;
            this.RelaseApplicationsID = RelaseApplicationsID;
            _Mode = enMode.Release;
        }
        public static clsDetainedReleaseLicense Find(int LicenseID) {
            int DetainID = -1;
            DateTime DetainDate = DateTime.MinValue;
            decimal FineFees = 0;
            int CreatedByUserID = -1;
            bool IsReleased = false;
            if (clsDetainedLicenseDataAccess.Find(LicenseID, ref DetainID, ref DetainDate, ref FineFees, ref CreatedByUserID, ref IsReleased))
            {
                return new clsDetainedReleaseLicense(DetainID, LicenseID, DetainDate, FineFees, CreatedByUserID, null, null, IsReleased, null);
            }
            else
            {
                return null;
            }


        }
        public static DataTable GetAllDetainedLicenses()
        {
            return clsDetainedLicenseDataAccess.GetAllDetainedLicenses();
        }
        private bool _DetianedLicense()
        {
            this.DetainedID = clsDetainedLicenseDataAccess.AddNewDetainedLicense(this.LicenseID, this.DetainedDate, this.PaidFines, (short)this.DetainedByUserID,this.IsReleased);
            return (this.DetainedID > 0);

        }
        private bool _ReleaseLicense()
        {
           
            return clsDetainedLicenseDataAccess.RelaseDetainedLicense(this.DetainedID, this.ReleasedDate.Value, (short)this.ReleasedByUserID.Value,  this.RelaseApplicationsID.Value);
        }
        public bool Save() {
            switch (_Mode)
            {
                case enMode.Detained:
                    if (_DetianedLicense())
                    {
                        _Mode = enMode.Release; // Change mode to Release after successful addition
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Release:
                    return _ReleaseLicense();
                default:
                    return false;
            }

        }

    }
}
