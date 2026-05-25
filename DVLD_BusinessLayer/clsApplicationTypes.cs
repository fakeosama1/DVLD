using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccessLayer;
namespace DVLD_BusinessLayer
{
   public class clsApplicationTypes
    {
        public int ApplicationTypeID { get; set; }
        public decimal ApplicationFees { get; set; }
        public string ApplicationTypeTitle { get; set; }
       private clsApplicationTypes(int applicationTypeID, decimal applicationFees, string applicationTypeTitle)
        {
            ApplicationTypeID = applicationTypeID;
            ApplicationFees = applicationFees;
            ApplicationTypeTitle = applicationTypeTitle;
        }
        public clsApplicationTypes()
        {
            ApplicationTypeID = 0;
            ApplicationFees = 0;
            ApplicationTypeTitle = string.Empty;
        }
        public static DataTable GetAllApplicationTypes()
        {
            return clsApplicationTypesDataAccess.GetAllApplicationTypes();
        }
        private  bool _UpdateApplicationTypes()
        {
            return clsApplicationTypesDataAccess.UpdateApplicationTypes(this.ApplicationTypeID,this.ApplicationFees,this.ApplicationTypeTitle);
        }
        public static clsApplicationTypes Find(int ApplicationTypeID)
        {
            decimal applicationFees = 0;
            string applicationTypeTitle = string.Empty;
            if (clsApplicationTypesDataAccess.Find(ApplicationTypeID, ref applicationFees, ref applicationTypeTitle))
            {
                return new clsApplicationTypes(ApplicationTypeID, applicationFees, applicationTypeTitle);
            }
            else
            {
                return null;
            }
        }
        public bool Save()
        {
            return _UpdateApplicationTypes();
        }
    }
}
