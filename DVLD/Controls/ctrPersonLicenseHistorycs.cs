using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_BusinessLayer;
namespace DVLD.Controls
{
    public partial class ctrPersonLicenseHistorycs: UserControl
    {
        public ctrPersonLicenseHistorycs()
        {
            InitializeComponent();
        }
       // private int PersonID;



        public void _LoadDriverHistory(int PersonID)
        {
            dgvDriverinternationalLicenseHistory.DataSource = clsInternationalLicenses.GetDriverInternationalLicenses(PersonID);
            dgvDriverLocalLicenseHistory.DataSource = clsLicense.GetAllLicense(PersonID);



        }
    }
}
