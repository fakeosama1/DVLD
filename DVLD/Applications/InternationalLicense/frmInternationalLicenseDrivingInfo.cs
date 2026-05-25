using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class frmInternationalLicenseDrivingInfo: Form
    {
        public frmInternationalLicenseDrivingInfo(int InternationalLicenseID)
        {
            InitializeComponent();
            _InternationalLicenseID = InternationalLicenseID;
        }
        private int _InternationalLicenseID;
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmInternationalLicenseDrivingInfo_Load(object sender, EventArgs e)
        {
            ctrInternationalLicenseDrivingInfo1.Driver_Details_Load(_InternationalLicenseID);

        }
    }
}
