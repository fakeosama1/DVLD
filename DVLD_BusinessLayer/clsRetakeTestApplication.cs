using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
   public class clsRetakeTestApplication : clsApplication
    {

        public clsRetakeTestApplication()
        {

            ApplicationStatus = enApplicationStatus.Completed;
            ApplicationTypeID = 7; // Retake Test Application
            ApplicationDate = DateTime.Now;
            LastStatusDate = DateTime.Now;
            CreatedByUserID = clsCurrentUser.UserID; // To be changed
            PaidFees = clsApplicationTypes.Find(ApplicationTypeID).ApplicationFees;

        }

    }
}
