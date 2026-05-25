using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DVLD_BusinessLayer
{
    public class clsReplacmentforLostLicenseApplcation : clsApplication
    {
        public clsReplacmentforLostLicenseApplcation() {
            ApplicationStatus = enApplicationStatus.Completed;
            ApplicationTypeID = 3; // for Lost License Application
            ApplicationDate = DateTime.Now;
            LastStatusDate = DateTime.Now;
            CreatedByUserID = clsCurrentUser.UserID; // To be changed
            PaidFees = clsApplicationTypes.Find(ApplicationTypeID).ApplicationFees;
        }
    }
}
