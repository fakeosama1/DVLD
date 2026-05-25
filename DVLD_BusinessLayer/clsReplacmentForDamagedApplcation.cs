using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class clsReplacmentForDamagedApplcation : clsApplication
    {
        public clsReplacmentForDamagedApplcation() {
            ApplicationStatus = enApplicationStatus.Completed;
            ApplicationTypeID = 4; // Replacement for Damaged License
            ApplicationDate = DateTime.Now;
            LastStatusDate = DateTime.Now;
            CreatedByUserID = clsCurrentUser.UserID; // To be changed
            PaidFees = clsApplicationTypes.Find(ApplicationTypeID).ApplicationFees;
        }
    }
}
