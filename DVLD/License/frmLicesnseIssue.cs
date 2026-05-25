using DVLD.Classes;
using DVLD_BusinessLayer;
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
    public partial class frmLicesnseIssue : Form
    {
        public frmLicesnseIssue(int Dvld)
        {
            InitializeComponent();
            _DVLD = Dvld;
        }
        private int _DVLD;
        private clsLocalDrivingLicnseApplications _LDLA;
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmLicesnseIssue_Load(object sender, EventArgs e)
        {
            ctrDrivingLicenseApplications1.LoadApplicationsPerson(_DVLD);

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _LDLA = clsLocalDrivingLicnseApplications.Find(_DVLD);
            if (_LDLA == null)
            {
                MessageBox.Show("The Local Driving License Application is not found");
                this.Close();
                return;

            }
            if (_LDLA.IsLicenseExistByPersonID())
            {
                MessageBox.Show("The Person already has a Driving License");
                this.Close();
                return;
            }
            int LicenseID = _LDLA.IssueLicenseForTheFirtTime(txtNote.Text, clsGlobal.CurrentUser.UserID);
            if (LicenseID != -1)
            {
                MessageBox.Show("The Driving License is issued successfully With ID of "+ LicenseID.ToString());
                this.Close();
            }
            else
            {
                MessageBox.Show("Error in issuing the Driving License");
            }

        }
    }
} 
