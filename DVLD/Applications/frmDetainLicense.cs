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
    public partial class frmDetainLicense: Form
    {
        public frmDetainLicense()
        {
            InitializeComponent();
            ctrDrivingLicenseInfo_WithFilter1.OnLicenseSelected += NewUpdatePersonDataBack;

        }
        private int _LicenseID;
        private clsDetainedReleaseLicense _DetainLicense;
        private void frmDetainLicense_Load(object sender, EventArgs e)
        {
            lblDetainDate.Text = DateTime.Now.ToShortDateString();
            lblCreatedBy.Text =clsGlobal.CurrentUser.Username;
        }
        private void NewUpdatePersonDataBack(int obj)
        {
            this._LicenseID = obj;
            lblLicenseID.Text = _LicenseID.ToString();
            llShowLicenseHistory.Enabled = true;
            if(clsLicense.isLicenseDetained(_LicenseID))
            {
                btnDetain.Enabled = false;
                MessageBox.Show("This OldLicense is already detained");
            }



        }
        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowDriverLicenseHistory frm = new frmShowDriverLicenseHistory(clsDriver.Find(clsLicense.Find(_LicenseID).DriverID).PersonID);
            frm.ShowDialog();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmDriverLicenseInfo frm = new frmDriverLicenseInfo(_LicenseID);
            frm.ShowDialog();
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to Detain OldLicense?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            _DetainLicense = new clsDetainedReleaseLicense();
            _DetainLicense.LicenseID = _LicenseID;
            _DetainLicense.DetainedDate = DateTime.Now;
            _DetainLicense.DetainedByUserID = (short)clsGlobal.CurrentUser.UserID;
            _DetainLicense.PaidFines = Convert.ToDecimal(txtFees.Text);
            _DetainLicense.IsReleased = false;
            if (_DetainLicense.Save())
            {
                MessageBox.Show("The OldLicense detained successfully");
                btnDetain.Enabled = false;
         
             ctrDrivingLicenseInfo_WithFilter1.LoadLicense(_LicenseID);
                ctrDrivingLicenseInfo_WithFilter1.FilterEnabled = false;
            }
            else
            {
                MessageBox.Show("Error in detaining the license");
            }



        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
