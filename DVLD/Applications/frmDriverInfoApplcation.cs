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
    public partial class frmDriverInfoApplcation: Form
    {
        public frmDriverInfoApplcation(int LocalDrivingInfoApplcation)
        {
            InitializeComponent();
            _LocalDrivingInfoApplcation = LocalDrivingInfoApplcation;
        }
        private int _LocalDrivingInfoApplcation;
        private void frmDriverInfoApplcation_Load(object sender, EventArgs e)
        {
            ctrDrivingLicenseApplications1.LoadApplicationsPerson(_LocalDrivingInfoApplcation);
        }
    }
}
