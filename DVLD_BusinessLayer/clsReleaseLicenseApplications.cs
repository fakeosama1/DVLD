using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class clsReleaseLicenseApplications :clsApplication
    {
        public clsReleaseLicenseApplications()
        {




            ApplicationStatus = enApplicationStatus.Completed;
            ApplicationTypeID = 5; // Release License Applications
            ApplicationDate = DateTime.Now;
            LastStatusDate = DateTime.Now;
            CreatedByUserID = clsCurrentUser.UserID; // To be changed
            PaidFees = clsApplicationTypes.Find(ApplicationTypeID).ApplicationFees;



        }
    }
}
