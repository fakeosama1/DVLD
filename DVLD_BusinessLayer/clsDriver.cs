using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class clsDriver
    {
        public int PersonID { get; set; }
        public int DriverID { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime CreatedDate { get; set; }
        public clsPerson PersonInfo
        {
            get
            {
                return clsPerson.Find(this.PersonID);
            }
        }
        public clsDriver()
        {
            PersonID = 0;
            DriverID = 0;
            CreatedByUserID = 0;
            CreatedDate = DateTime.MinValue;
        }
        private clsDriver(int personID, int driverID, int createdByUserID, DateTime createdDate)
        {
            PersonID = personID;
            DriverID = driverID;
            CreatedByUserID = createdByUserID;
            CreatedDate = createdDate;
        }
        private clsDriver(int PersonID,int DriverID)
        {
            this.PersonID = PersonID;
            this.DriverID = DriverID;
        }
        public static DataTable GetAllDirvers()
        {
            return clsDriversDataAccess.GetAllDrivers();
        }
        private bool _AddNewDriver()
        {
            this.DriverID = clsDriversDataAccess.AddNewDriver(this.PersonID, this.CreatedByUserID);
            return (this.DriverID > 0);
        }
        public bool Save()
        {
            return _AddNewDriver();
        }
        public static clsDriver GetDriverID(int PersonID)
        {
            int DriverID = 0;
            if(clsDriversDataAccess.FindDriverID(PersonID,ref DriverID))
            {
                return new clsDriver(PersonID, DriverID);
            }
            else
            {
                return null;
            }
        }
        public static clsDriver Find(int DriverID)
        {
            int PersonID = 0;
            int CreatedByUserID = 0;
            DateTime CreatedDate = DateTime.MinValue;
            if (clsDriversDataAccess.Find(DriverID, ref PersonID, ref CreatedByUserID, ref CreatedDate))
            {
                return new clsDriver(PersonID, DriverID, CreatedByUserID, CreatedDate);
            }
            else
            {
                return null;
            }
        }
        public static bool IsDriverExist(int PersonID) { 
        
        return clsDriversDataAccess.IsDriverExist(PersonID);

        }
    }
}
