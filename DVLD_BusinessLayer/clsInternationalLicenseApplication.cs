using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class clsInternationalLicenseApplication : clsApplication
    {
        public clsInternationalLicenseApplication()
        {




            ApplicationStatus = enApplicationStatus.Completed;
            ApplicationTypeID = 6; // International License Application
            ApplicationDate = DateTime.Now;
            LastStatusDate = DateTime.Now;
            CreatedByUserID = clsCurrentUser.UserID; // To be changed
            PaidFees = clsApplicationTypes.Find(ApplicationTypeID).ApplicationFees;



        }
    }
}
